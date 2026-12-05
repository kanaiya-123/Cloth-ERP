// CLOTHERP - Chart.js Visualizations & ERP Analytics with Dynamic Theme Adaptation

let heroChartInstance = null;
let monthlySalesChartInstance = null;
let purchaseVsSalesChartInstance = null;
let categoryDonutChartInstance = null;

/**
 * Safe Theme Detector (works in all environments, scripts or modules)
 */
function getAppTheme() {
    if (typeof window !== 'undefined' && window.getCurrentTheme && typeof window.getCurrentTheme === 'function') {
        try { return window.getCurrentTheme(); } catch (e) {}
    }
    if (typeof document !== 'undefined') {
        if (document.documentElement.classList.contains('dark') || document.documentElement.getAttribute('data-theme') === 'dark') {
            return 'dark';
        }
    }
    return 'light';
}

function getChartColors() {
    const isDark = getAppTheme() === 'dark';
    return {
        textColor: isDark ? '#94A3B8' : '#334155',
        gridColor: isDark ? 'rgba(255, 255, 255, 0.06)' : 'rgba(15, 23, 42, 0.08)',
        purchaseBarColor: isDark ? '#334155' : '#94A3B8',
        salesBarColor: '#4F46E5',
        tooltipBg: isDark ? '#0F172A' : '#FFFFFF',
        tooltipTitle: isDark ? '#F8FAFC' : '#0F172A',
        tooltipBody: isDark ? '#94A3B8' : '#334155',
        tooltipBorder: isDark ? '#1E293B' : '#E2E8F0'
    };
}

function applyChartDefaults() {
    if (typeof Chart === 'undefined') return;
    const colors = getChartColors();
    Chart.defaults.color = colors.textColor;
    Chart.defaults.font.family = "'Plus Jakarta Sans', system-ui, -apple-system, sans-serif";
    if (Chart.defaults.plugins && Chart.defaults.plugins.tooltip) {
        Chart.defaults.plugins.tooltip.backgroundColor = colors.tooltipBg;
        Chart.defaults.plugins.tooltip.titleColor = colors.tooltipTitle;
        Chart.defaults.plugins.tooltip.bodyColor = colors.tooltipBody;
        Chart.defaults.plugins.tooltip.borderColor = colors.tooltipBorder;
        Chart.defaults.plugins.tooltip.borderWidth = 1;
        Chart.defaults.plugins.tooltip.padding = 10;
        Chart.defaults.plugins.tooltip.cornerRadius = 8;
        Chart.defaults.plugins.tooltip.titleFont = { weight: '700', size: 12 };
        Chart.defaults.plugins.tooltip.bodyFont = { weight: '500', size: 11 };
    }
}

/**
 * Initializes all charts on index.html
 */
function initAllCharts() {
    if (typeof Chart === 'undefined') return;
    applyChartDefaults();
    initHeroMiniChart();
    initMonthlySalesChart();
    initPurchaseVsSalesChart();
    initCategoryDonutChart();
}

// Mini Chart in Hero Dashboard Preview
function initHeroMiniChart() {
    const ctx = document.getElementById('heroMiniChart');
    if (!ctx) return;

    if (heroChartInstance) {
        try { heroChartInstance.destroy(); } catch (e) {}
    }

    const colors = getChartColors();
    heroChartInstance = new Chart(ctx, {
        type: 'line',
        data: {
            labels: ['10 AM', '12 PM', '2 PM', '4 PM', '6 PM', '8 PM'],
            datasets: [{
                label: "Today's Hourly Revenue (₹)",
                data: [12400, 24600, 18900, 38500, 52300, 84200],
                borderColor: '#3b82f6',
                borderWidth: 2.5,
                fill: true,
                backgroundColor: (context) => {
                    const chart = context.chart;
                    const { ctx, chartArea } = chart;
                    if (!chartArea) return 'rgba(59, 130, 246, 0.1)';
                    const gradient = ctx.createLinearGradient(0, chartArea.top, 0, chartArea.bottom);
                    gradient.addColorStop(0, 'rgba(59, 130, 246, 0.28)');
                    gradient.addColorStop(1, 'rgba(59, 130, 246, 0.0)');
                    return gradient;
                },
                tension: 0.4,
                pointRadius: 3,
                pointHoverRadius: 6,
                pointBackgroundColor: '#3b82f6',
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: { display: false },
                tooltip: {
                    callbacks: {
                        label: (ctx) => ` Sales: ₹${ctx.parsed.y.toLocaleString('en-IN')}`
                    }
                }
            },
            scales: {
                x: {
                    grid: { display: false },
                    ticks: { color: colors.textColor, font: { size: 10 } }
                },
                y: {
                    display: false,
                    grid: { display: false }
                }
            }
        }
    });
}

// 1. Monthly Sales Trend Chart (Reports & Analytics Section)
function initMonthlySalesChart() {
    const ctx = document.getElementById('monthlySalesChart');
    if (!ctx) return;

    if (monthlySalesChartInstance) {
        try { monthlySalesChartInstance.destroy(); } catch (e) {}
    }

    const isDark = getAppTheme() === 'dark';
    const colors = getChartColors();
    const salesColor = isDark ? '#38bdf8' : '#0284c7';
    const marginColor = isDark ? '#10b981' : '#059669';

    monthlySalesChartInstance = new Chart(ctx, {
        type: 'line',
        data: {
            labels: ['Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec', 'Jan', 'Feb', 'Mar'],
            datasets: [
                {
                    label: 'Gross Sales (₹ in Lakhs)',
                    data: [8.2, 9.4, 11.1, 10.8, 12.5, 14.2, 16.8, 19.5, 18.2, 15.0, 16.4, 21.0],
                    borderColor: salesColor,
                    backgroundColor: isDark ? 'rgba(56, 189, 248, 0.15)' : 'rgba(2, 132, 199, 0.12)',
                    fill: true,
                    borderWidth: 3,
                    tension: 0.35,
                    pointRadius: 4,
                    pointHoverRadius: 6,
                    pointBackgroundColor: salesColor
                },
                {
                    label: 'Net Margin (₹ in Lakhs)',
                    data: [2.1, 2.6, 3.2, 3.0, 3.8, 4.4, 5.2, 6.1, 5.8, 4.6, 5.1, 6.9],
                    borderColor: marginColor,
                    borderDash: [5, 5],
                    borderWidth: 2.5,
                    tension: 0.35,
                    pointRadius: 3.5,
                    pointHoverRadius: 5.5,
                    pointBackgroundColor: marginColor
                }
            ]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            interaction: {
                mode: 'index',
                intersect: false
            },
            plugins: {
                legend: {
                    position: 'top',
                    align: 'end',
                    labels: { boxWidth: 12, usePointStyle: true, color: colors.textColor, font: { size: 11, weight: '600' } }
                },
                tooltip: {
                    callbacks: {
                        label: (ctx) => ` ${ctx.dataset.label}: ₹${ctx.parsed.y} Lakhs`
                    }
                }
            },
            scales: {
                x: {
                    grid: { color: colors.gridColor },
                    ticks: { color: colors.textColor, font: { size: 11, weight: '500' } }
                },
                y: {
                    grid: { color: colors.gridColor },
                    ticks: {
                        color: colors.textColor,
                        font: { size: 11, weight: '500' },
                        callback: (v) => `₹${v}L`
                    }
                }
            }
        }
    });
}

// 2. Purchase vs Sales Overview Chart
function initPurchaseVsSalesChart() {
    const ctx = document.getElementById('purchaseVsSalesChart');
    if (!ctx) return;

    if (purchaseVsSalesChartInstance) {
        try { purchaseVsSalesChartInstance.destroy(); } catch (e) {}
    }

    const colors = getChartColors();
    purchaseVsSalesChartInstance = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: ['Q1 (Apr-Jun)', 'Q2 (Jul-Sep)', 'Q3 (Oct-Dec)', 'Q4 (Jan-Mar)'],
            datasets: [
                {
                    label: 'Sales Revenue',
                    data: [28.7, 37.5, 54.5, 52.4],
                    backgroundColor: colors.salesBarColor,
                    borderRadius: 6
                },
                {
                    label: 'Purchases (Fabric & Garments)',
                    data: [19.2, 24.8, 36.0, 33.1],
                    backgroundColor: colors.purchaseBarColor,
                    borderRadius: 6
                }
            ]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: {
                    position: 'top',
                    align: 'end',
                    labels: { boxWidth: 12, color: colors.textColor, font: { size: 11, weight: '600' } }
                },
                tooltip: {
                    callbacks: {
                        label: (ctx) => ` ${ctx.dataset.label}: ₹${ctx.parsed.y}L`
                    }
                }
            },
            scales: {
                x: {
                    grid: { display: false },
                    ticks: { color: colors.textColor, font: { size: 11, weight: '600' } }
                },
                y: {
                    grid: { color: colors.gridColor },
                    ticks: {
                        color: colors.textColor,
                        font: { size: 11 },
                        callback: (v) => `₹${v}L`
                    }
                }
            }
        }
    });
}

// 3. Category Sales Donut Chart
function initCategoryDonutChart() {
    const ctx = document.getElementById('categoryDonutChart');
    if (!ctx) return;

    if (categoryDonutChartInstance) {
        try { categoryDonutChartInstance.destroy(); } catch (e) {}
    }

    const isDark = getAppTheme() === 'dark';
    const colors = getChartColors();
    categoryDonutChartInstance = new Chart(ctx, {
        type: 'doughnut',
        data: {
            labels: ['Formal Shirts', 'Casual Denim', 'Ethnic Wear', 'Knitwear & T-Shirts', 'Accessories'],
            datasets: [{
                data: [38, 26, 18, 12, 6],
                backgroundColor: [
                    '#0284c7',
                    '#6366f1',
                    '#10b981',
                    '#f59e0b',
                    '#8b5cf6'
                ],
                borderWidth: 2,
                borderColor: isDark ? '#0f172a' : '#ffffff',
                hoverOffset: 6
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            cutout: '68%',
            plugins: {
                legend: {
                    position: 'bottom',
                    labels: { boxWidth: 10, padding: 12, color: colors.textColor, font: { size: 11, weight: '600' } }
                },
                tooltip: {
                    callbacks: {
                        label: (ctx) => ` ${ctx.label}: ${ctx.parsed}% of Total Sales`
                    }
                }
            }
        }
    });
}

/**
 * Runner with automatic retry if Chart.js is loading asynchronously
 */
function runChartInit() {
    if (typeof Chart === 'undefined') {
        let attempts = 0;
        const interval = setInterval(() => {
            attempts++;
            if (typeof Chart !== 'undefined') {
                clearInterval(interval);
                initAllCharts();
            } else if (attempts > 30) {
                clearInterval(interval);
            }
        }, 100);
        return;
    }
    initAllCharts();
}

if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', runChartInit);
} else {
    runChartInit();
}

// Re-render charts on theme change
window.addEventListener('themeChanged', () => {
    initAllCharts();
});

// Also observe class / data-theme mutations on html element
if (typeof MutationObserver !== 'undefined' && typeof document !== 'undefined') {
    const observer = new MutationObserver((mutations) => {
        for (const m of mutations) {
            if (m.attributeName === 'class' || m.attributeName === 'data-theme') {
                initAllCharts();
                break;
            }
        }
    });
    observer.observe(document.documentElement, { attributes: true, attributeFilter: ['class', 'data-theme'] });
}

// Window attachment for manual invocation
if (typeof window !== 'undefined') {
    window.initAllCharts = initAllCharts;
}
