// CLOTHERP - Central SQL Server Payment Gateway Service (Cash, Cashfree, AuraPay UPI QR)
import { apiClient } from './apiClient.js';

class PaymentGatewayService {
    async getTransactions(params = {}) {
        const qs = new URLSearchParams();
        if (params.page) qs.set('page', params.page);
        if (params.pageSize) qs.set('pageSize', params.pageSize);
        if (params.provider) qs.set('provider', params.provider);
        if (params.status) qs.set('status', params.status);
        if (params.dateFilter) qs.set('dateFilter', params.dateFilter);
        if (params.fromDate) qs.set('fromDate', params.fromDate);
        if (params.toDate) qs.set('toDate', params.toDate);
        if (params.search) qs.set('search', params.search);
        return await apiClient.get(`/payments?${qs.toString()}`);
    }

    async getTransactionById(id) {
        return await apiClient.get(`/payments/${id}`);
    }

    async getByInvoice(invoiceId) {
        return await apiClient.get(`/payments/invoice/${invoiceId}`);
    }

    async getReports(fromDate = '', toDate = '') {
        const qs = new URLSearchParams();
        if (fromDate) qs.set('fromDate', fromDate);
        if (toDate) qs.set('toDate', toDate);
        return await apiClient.get(`/payments/reports?${qs.toString()}`);
    }

    async recordCash(invoiceId, amount, notes = '') {
        return await apiClient.post('/payments/cash', { invoiceId: Number(invoiceId), amount: Number(amount), notes });
    }

    async createAuraPayOrder(invoiceId, amount, customerName = '', customerEmail = '', notes = '') {
        return await apiClient.post('/payments/aurapay/create', {
            invoiceId: Number(invoiceId),
            amount: Number(amount),
            customerName,
            customerEmail,
            notes
        });
    }

    async createCashfreeOrder(invoiceId, amount, customerName = '', customerEmail = '', notes = '') {
        return await apiClient.post('/payments/cashfree/create', {
            invoiceId: Number(invoiceId),
            amount: Number(amount),
            customerName,
            customerEmail,
            notes
        });
    }

    async submitUtr(txId, utr) {
        return await apiClient.post(`/payments/${txId}/submit-utr`, { utr });
    }

    async verifySettlement(txId, utr, verifiedAmount, notes = '') {
        return await apiClient.post(`/payments/${txId}/verify-settlement`, {
            utr,
            verifiedAmount: Number(verifiedAmount),
            notes
        });
    }

    async markFailed(txId, reason) {
        return await apiClient.post(`/payments/${txId}/fail`, { reason });
    }

    async initiateRefund(txId, refundAmount, refundReason, providerConfirmed = false, providerRefundReference = '') {
        return await apiClient.post(`/payments/${txId}/refund`, {
            refundAmount: Number(refundAmount),
            refundReason,
            providerConfirmed: Boolean(providerConfirmed),
            providerRefundReference
        });
    }

    printReceipt(tx) {
        const html = `<!DOCTYPE html><html><head><title>Payment Receipt - ${tx.transactionReference}</title>
        <style>
            body{font-family:Arial,sans-serif;padding:24px;color:#0f172a;background:#fff}
            .card{max-width:620px;margin:0 auto;border:1.5px solid #1e3a8a;border-radius:10px;padding:24px}
            .hdr{display:flex;justify-content:space-between;align-items:center;border-bottom:2px solid #1e3a8a;padding-bottom:12px;margin-bottom:16px}
            .brand{font-size:20px;font-weight:800;color:#1e3a8a}
            .badge{padding:4px 10px;border-radius:999px;font-size:12px;font-weight:700;background:#dcfce7;color:#166534}
            table{width:100%;border-collapse:collapse;margin-top:12px}
            td{padding:8px 6px;border-bottom:1px solid #e2e8f0;font-size:13px}
            td.k{font-weight:700;color:#475569;width:42%}
            .amt{font-size:22px;font-weight:800;color:#1e3a8a;margin:12px 0}
            .ftr{margin-top:20px;font-size:11px;color:#64748b;text-align:center}
        </style></head><body>
        <div class="card">
            <div class="hdr">
                <div><div class="brand">CLOTHERP ERP</div><div style="font-size:12px;color:#475569">Official SQL Server Payment Receipt</div></div>
                <div class="badge">${tx.paymentStatus}</div>
            </div>
            <div class="amt">₹${Number(tx.amount || 0).toLocaleString('en-IN', { minimumFractionDigits: 2 })} ${tx.currency || 'INR'}</div>
            <table>
                <tr><td class="k">Invoice Number</td><td>${tx.invoiceNumber}</td></tr>
                <tr><td class="k">Customer Name</td><td>${tx.customerName}</td></tr>
                <tr><td class="k">Order ID</td><td>${tx.orderId}</td></tr>
                <tr><td class="k">Transaction Reference</td><td>${tx.transactionReference}</td></tr>
                <tr><td class="k">Payment Provider / Method</td><td>${tx.paymentProvider} / ${tx.paymentMethod}</td></tr>
                <tr><td class="k">UTR / Gateway Ref</td><td>${tx.utr || tx.gatewayTransactionId || '—'}</td></tr>
                <tr><td class="k">Payment Date</td><td>${new Date(tx.paymentDate).toLocaleString('en-IN')}</td></tr>
                <tr><td class="k">Verified At</td><td>${tx.verifiedAt ? new Date(tx.verifiedAt).toLocaleString('en-IN') : 'Pending Verification'}</td></tr>
                <tr><td class="k">Refund Status</td><td>${tx.refundStatus || 'None'}</td></tr>
            </table>
            <div class="ftr">Generated from CLOTHERP SQL Server Payment Ledger • Print or Save as PDF</div>
        </div>
        <script>window.onload=function(){window.print();};</script>
        </body></html>`;

        const w = window.open('', '_blank', 'width=760,height=720');
        if (w) {
            w.document.open();
            w.document.write(html);
            w.document.close();
        }
    }
}

export const paymentGatewayService = new PaymentGatewayService();
