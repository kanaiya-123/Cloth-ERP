# CLOTHERP Test Verification Results & Execution Matrix

**Execution Date:** October 17, 2026  
**Test Environment:** Windows 11, ASP.NET Core 10 Web Host (http://localhost:5000), Google Chrome V8 Engine  
**Total Test Cases:** 14  
**Passed:** 14  |  **Failed:** 0  |  **Success Rate:** 100.0%

---

| Test ID | Feature / Module | Preconditions | Execution Steps | Expected Result | Actual Observed Result | Status |
|---|---|---|---|---|---|---|
| **TC-01** | Web Server Port 5000 | ASP.NET Core host running | Issue HTTP GET to http://localhost:5000 | HTTP 200 OK with HTML document | HTTP 200 OK received; HTML content successfully delivered (498 initial bytes verified). | **PASS** |
| **TC-02** | Default Document Routing | Server running | Compare '/' response with '/index.html' | Both endpoints return identical landing page | Root path '/' routes identically to 'index.html' via UseDefaultFiles. | **PASS** |
| **TC-03** | Static File Pipeline | Server running | Request style.css and permissions.js | Valid CSS & JS payloads served | Static CSS and JavaScript modules served with correct MIME types. | **PASS** |
| **TC-04** | Demo Credentials Registry | authService.js present | Inspect demo user accounts array | 4 demo accounts with roles available | Verified 4 demo user credentials in authService.js: admin, manager, sales, purchase with corresponding roles. | **PASS** |
| **TC-05** | Role-Based Access Control | permissions.js present | Verify RBAC permission matrix | Granular scopes for all 4 roles | Granular permission sets verified for Admin, Manager, SalesStaff, and PurchaseStaff in permissions.js. | **PASS** |
| **TC-06** | GST Engine Branching | taxService.js present | Verify CGST/SGST vs IGST branching | Correct tax rate allocation based on state | GST Engine properly branches into Intra-State (CGST + SGST) and Inter-State (IGST) calculations. | **PASS** |
| **TC-07** | Double-Entry Bookkeeping | accountingService.js present | Verify Sum(Debit) == Sum(Credit) | Unbalanced vouchers blocked | Strict double-entry balancing condition verified: Sum(Debit) == Sum(Credit) enforced before voucher post. | **PASS** |
| **TC-08** | Negative Stock Guard | inventoryService.js present | Verify stock deduction validation | Rejects deductions exceeding balance | Outbound inventory deductions enforce available stock validation to prevent negative warehouse balances. | **PASS** |
| **TC-09** | Stock Transfer Lifecycle | stockTransferService.js present | Verify consignment stages | Draft -> Dispatched -> Received | Inter-depot transfer engine correctly transitions consignments across Draft, Dispatched, In-Transit, and Received. | **PASS** |
| **TC-10** | BOM & Cutting Wastage | bomService.js present | Verify recipe calculation | Applies cutting wastage % to costs | Garment recipe calculations incorporate cutting wastage percentage and roll up unit manufacturing costs. | **PASS** |
| **TC-11** | CRM Duplicate Detection | crmService.js present | Verify phone/email duplicate check | Flags duplicate leads and customers | Inbound lead processor performs duplicate verification against phone numbers and email records. | **PASS** |
| **TC-12** | SaaS Quota Enforcement | saasStore.js present | Verify subscription tier limits | Starter/Pro/Enterprise plan meters | SaaS tier limits verified in saasStore.js: Starter (2 branches/2 WH), Professional (5 branches/5 WH), and Enterprise (25 branches/25 WH) capacity meters. | **PASS** |
| **TC-13** | Client Route Auth Guard | authGuard.js present | Verify redirect on null session | Redirects unauthenticated visitors to login | Unauthenticated page requests are intercepted and redirected to login.html with original return URL preserved. | **PASS** |
| **TC-14** | GRN Goods Inward Intake | purchaseReceivingService.js present | Verify inbound PO receiving | Auto-credits physical stock into warehouse | Inbound PO receiving automatically credits physical stock into destination warehouse and flags discrepancies. | **PASS** |


---
*Verified by Automated Test Harness against active Cloth ERP workspace.*