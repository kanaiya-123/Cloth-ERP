// CLOTHERP - Pure JS ISO/IEC 18004 QR Code Generator (Byte Mode, ECC Level M)
// Zero external dependencies; renders crisp SVG & Data URI for HTML & html2pdf.js

const EC_CODEWORDS_M = [
    0, 10, 16, 26, 18, 24, 16, 18, 22, 22, 26, 30, 22
];
const NUM_BLOCKS_M = [
    0, 1, 1, 1, 2, 2, 4, 4, 4, 5, 5, 5, 8
];
const TOTAL_CODEWORDS = [
    0, 26, 44, 70, 100, 134, 172, 196, 242, 292, 346, 404, 466
];
const ALIGN_PATTERNS = [
    [], [], [6, 18], [6, 22], [6, 26], [6, 30], [6, 34],
    [6, 22, 38], [6, 24, 42], [6, 26, 46], [6, 28, 50], [6, 30, 54], [6, 32, 58]
];

// GF(256) log/exp tables for Reed-Solomon (primitive poly 0x11D)
const GF_EXP = new Uint8Array(512);
const GF_LOG = new Uint8Array(256);
(() => {
    let x = 1;
    for (let i = 0; i < 255; i++) {
        GF_EXP[i] = x;
        GF_LOG[x] = i;
        x <<= 1;
        if (x & 0x100) x ^= 0x11d;
    }
    for (let i = 255; i < 512; i++) GF_EXP[i] = GF_EXP[i - 255];
})();

function gfMul(a, b) {
    if (a === 0 || b === 0) return 0;
    return GF_EXP[GF_LOG[a] + GF_LOG[b]];
}

function rsGeneratorPoly(degree) {
    let poly = [1];
    for (let i = 0; i < degree; i++) {
        const next = new Array(poly.length + 1).fill(0);
        const factor = GF_EXP[i];
        for (let j = 0; j < poly.length; j++) {
            next[j] ^= poly[j];
            next[j + 1] ^= gfMul(poly[j], factor);
        }
        poly = next;
    }
    return poly;
}

function rsRemainder(data, ecLen) {
    const gen = rsGeneratorPoly(ecLen);
    const res = new Uint8Array(data.length + ecLen);
    res.set(data);
    for (let i = 0; i < data.length; i++) {
        const coef = res[i];
        if (coef !== 0) {
            for (let j = 0; j < gen.length; j++) {
                res[i + j] ^= gfMul(gen[j], coef);
            }
        }
    }
    return res.slice(data.length);
}

function getBchTypeInfo(data) {
    let d = data << 10;
    while (getBchDigit(d) - getBchDigit(0x537) >= 0) {
        d ^= 0x537 << (getBchDigit(d) - getBchDigit(0x537));
    }
    return ((data << 10) | d) ^ 0x5412;
}

function getBchTypeNumber(data) {
    let d = data << 12;
    while (getBchDigit(d) - getBchDigit(0x1f25) >= 0) {
        d ^= 0x1f25 << (getBchDigit(d) - getBchDigit(0x1f25));
    }
    return (data << 12) | d;
}

function getBchDigit(data) {
    let digit = 0;
    while (data !== 0) {
        digit++;
        data >>>= 1;
    }
    return digit;
}

function encodeQrMatrix(text) {
    const bytes = new TextEncoder().encode(text);
    let version = 1;
    for (; version <= 12; version++) {
        const dataCapBytes = TOTAL_CODEWORDS[version] - EC_CODEWORDS_M[version] * NUM_BLOCKS_M[version];
        const headerBits = 4 + (version < 10 ? 8 : 16);
        if (headerBits + bytes.length * 8 <= dataCapBytes * 8) break;
    }
    if (version > 12) version = 12;

    const totalCw = TOTAL_CODEWORDS[version];
    const ecPerBlock = EC_CODEWORDS_M[version];
    const blocks = NUM_BLOCKS_M[version];
    const dataCwTotal = totalCw - ecPerBlock * blocks;

    // Build bit stream (Byte mode = 0100)
    const bits = [];
    const pushBits = (val, len) => {
        for (let i = len - 1; i >= 0; i--) bits.push((val >>> i) & 1);
    };
    pushBits(0b0100, 4);
    pushBits(bytes.length, version < 10 ? 8 : 16);
    for (const b of bytes) pushBits(b, 8);

    const maxBits = dataCwTotal * 8;
    const termLen = Math.min(4, maxBits - bits.length);
    pushBits(0, termLen);
    while (bits.length % 8 !== 0) bits.push(0);

    const padBytes = [0xec, 0x11];
    let padIdx = 0;
    while (bits.length < maxBits) {
        pushBits(padBytes[padIdx % 2], 8);
        padIdx++;
    }

    const dataBytes = new Uint8Array(dataCwTotal);
    for (let i = 0; i < dataCwTotal; i++) {
        let v = 0;
        for (let b = 0; b < 8; b++) v = (v << 1) | bits[i * 8 + b];
        dataBytes[i] = v;
    }

    // Split into blocks & compute RS ECC
    const shortBlockLen = Math.floor(dataCwTotal / blocks);
    const numLongBlocks = dataCwTotal % blocks;
    const numShortBlocks = blocks - numLongBlocks;

    const dataBlocks = [];
    const ecBlocks = [];
    let offset = 0;
    for (let b = 0; b < blocks; b++) {
        const len = shortBlockLen + (b >= numShortBlocks ? 1 : 0);
        const slice = dataBytes.slice(offset, offset + len);
        offset += len;
        dataBlocks.push(slice);
        ecBlocks.push(rsRemainder(slice, ecPerBlock));
    }

    // Interleave codewords
    const codewords = [];
    const maxDataLen = shortBlockLen + (numLongBlocks > 0 ? 1 : 0);
    for (let i = 0; i < maxDataLen; i++) {
        for (let b = 0; b < blocks; b++) {
            if (i < dataBlocks[b].length) codewords.push(dataBlocks[b][i]);
        }
    }
    for (let i = 0; i < ecPerBlock; i++) {
        for (let b = 0; b < blocks; b++) {
            codewords.push(ecBlocks[b][i]);
        }
    }

    // Build matrix
    const size = version * 4 + 17;
    const modules = Array.from({ length: size }, () => new Int8Array(size).fill(-1));
    const isFunction = Array.from({ length: size }, () => new Uint8Array(size));

    const setFunc = (r, c, val) => {
        if (r >= 0 && r < size && c >= 0 && c < size) {
            modules[r][c] = val ? 1 : 0;
            isFunction[r][c] = 1;
        }
    };

    const drawFinder = (row, col) => {
        for (let dr = -1; dr <= 7; dr++) {
            for (let dc = -1; dc <= 7; dc++) {
                const r = row + dr;
                const c = col + dc;
                if (r < 0 || r >= size || c < 0 || c >= size) continue;
                const on =
                    (dr >= 0 && dr <= 6 && (dc === 0 || dc === 6)) ||
                    (dc >= 0 && dc <= 6 && (dr === 0 || dr === 6)) ||
                    (dr >= 2 && dr <= 4 && dc >= 2 && dc <= 4);
                setFunc(r, c, on);
            }
        }
    };

    drawFinder(0, 0);
    drawFinder(0, size - 7);
    drawFinder(size - 7, 0);

    // Alignment patterns
    const pos = ALIGN_PATTERNS[version];
    for (const r of pos) {
        for (const c of pos) {
            if (isFunction[r][c]) continue;
            for (let dr = -2; dr <= 2; dr++) {
                for (let dc = -2; dc <= 2; dc++) {
                    setFunc(r + dr, c + dc, Math.max(Math.abs(dr), Math.abs(dc)) !== 1);
                }
            }
        }
    }

    // Timing patterns
    for (let i = 8; i < size - 8; i++) {
        if (!isFunction[6][i]) setFunc(6, i, i % 2 === 0);
        if (!isFunction[i][6]) setFunc(i, 6, i % 2 === 0);
    }

    // Dark module & reserve format info
    setFunc(size - 8, 8, 1);
    for (let i = 0; i < 9; i++) {
        if (!isFunction[8][i]) setFunc(8, i, 0);
        if (!isFunction[i][8]) setFunc(i, 8, 0);
    }
    for (let i = 0; i < 8; i++) {
        if (!isFunction[8][size - 1 - i]) setFunc(8, size - 1 - i, 0);
        if (!isFunction[size - 1 - i][8]) setFunc(size - 1 - i, 8, 0);
    }

    if (version >= 7) {
        const vBits = getBchTypeNumber(version);
        for (let i = 0; i < 18; i++) {
            const bit = (vBits >> i) & 1;
            const a = Math.floor(i / 3);
            const b = (i % 3) + size - 11;
            setFunc(a, b, bit);
            setFunc(b, a, bit);
        }
    }

    // Place data bits (zigzag)
    let bitIdx = 0;
    const totalBits = codewords.length * 8;
    for (let right = size - 1; right >= 1; right -= 2) {
        if (right === 6) right = 5;
        for (let vert = 0; vert < size; vert++) {
            for (let j = 0; j < 2; j++) {
                const c = right - j;
                const upward = ((right + 1) & 2) === 0;
                const r = upward ? size - 1 - vert : vert;
                if (!isFunction[r][c] && bitIdx < totalBits) {
                    const cw = codewords[bitIdx >> 3];
                    const bit = (cw >> (7 - (bitIdx & 7))) & 1;
                    modules[r][c] = bit;
                    bitIdx++;
                } else if (!isFunction[r][c]) {
                    modules[r][c] = 0;
                }
            }
        }
    }

    // Try all 8 masks and pick lowest penalty
    const maskFn = [
        (r, c) => (r + c) % 2 === 0,
        (r) => r % 2 === 0,
        (r, c) => c % 3 === 0,
        (r, c) => (r + c) % 3 === 0,
        (r, c) => (Math.floor(r / 2) + Math.floor(c / 3)) % 2 === 0,
        (r, c) => ((r * c) % 2) + ((r * c) % 3) === 0,
        (r, c) => (((r * c) % 2) + ((r * c) % 3)) % 2 === 0,
        (r, c) => (((r + c) % 2) + ((r * c) % 3)) % 2 === 0
    ];

    let bestMask = 0;
    let bestScore = Infinity;
    let bestModules = null;

    for (let m = 0; m < 8; m++) {
        const grid = modules.map((row, r) =>
            row.map((val, c) => (isFunction[r][c] ? val : val ^ (maskFn[m](r, c) ? 1 : 0)))
        );
        // Apply format info (ECC M = 00)
        const fmt = getBchTypeInfo((0 << 3) | m);
        for (let i = 0; i < 15; i++) {
            const bit = (fmt >> i) & 1;
            if (i < 6) grid[i][8] = bit;
            else if (i < 8) grid[i + 1][8] = bit;
            else grid[size - 15 + i][8] = bit;

            if (i < 8) grid[8][size - 1 - i] = bit;
            else if (i < 9) grid[8][15 - i] = bit;
            else grid[8][14 - i] = bit;
        }
        grid[size - 8][8] = 1;

        // Simple penalty evaluation
        let score = 0;
        for (let r = 0; r < size; r++) {
            let run = 1;
            for (let c = 1; c < size; c++) {
                if (grid[r][c] === grid[r][c - 1]) {
                    run++;
                    if (run === 5) score += 3;
                    else if (run > 5) score += 1;
                } else run = 1;
            }
        }
        for (let c = 0; c < size; c++) {
            let run = 1;
            for (let r = 1; r < size; r++) {
                if (grid[r][c] === grid[r - 1][c]) {
                    run++;
                    if (run === 5) score += 3;
                    else if (run > 5) score += 1;
                } else run = 1;
            }
        }
        for (let r = 0; r < size - 1; r++) {
            for (let c = 0; c < size - 1; c++) {
                const v = grid[r][c];
                if (v === grid[r][c + 1] && v === grid[r + 1][c] && v === grid[r + 1][c + 1]) {
                    score += 3;
                }
            }
        }
        if (score < bestScore) {
            bestScore = score;
            bestMask = m;
            bestModules = grid;
        }
    }

    return bestModules;
}

export function generateQrSvg(text, size = 110) {
    const grid = encodeQrMatrix(String(text || ''));
    const count = grid.length;
    const quiet = 2;
    const total = count + quiet * 2;
    let paths = '';
    for (let r = 0; r < count; r++) {
        for (let c = 0; c < count; c++) {
            if (grid[r][c] === 1) {
                paths += `M${c + quiet},${r + quiet}h1v1h-1z`;
            }
        }
    }
    return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${total} ${total}" width="${size}" height="${size}" shape-rendering="crispEdges"><rect width="${total}" height="${total}" fill="#ffffff"/><path d="${paths}" fill="#000000"/></svg>`;
}

export function generateQrDataUri(text, size = 110) {
    const svg = generateQrSvg(text, size);
    return `data:image/svg+xml;utf8,${encodeURIComponent(svg)}`;
}

export function buildUpiPaymentUri({ upiId, payeeName, amount, invoiceNumber, note }) {
    const pa = (upiId || 'clotherp@barodampay').trim();
    const pn = (payeeName || 'CLOTHERP').trim();
    const tn = (note || `Payment for ${invoiceNumber || 'Invoice'}`).trim();
    const numAmount = Number(amount) || 0;
    const params = new URLSearchParams({
        pa,
        pn,
        cu: 'INR',
        tn
    });
    if (numAmount > 0) {
        params.set('am', numAmount.toFixed(2));
    }
    return `upi://pay?${params.toString()}`;
}
