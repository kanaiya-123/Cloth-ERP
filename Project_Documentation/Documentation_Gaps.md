# CLOTHERP: Documentation Gaps, Unverified Claims & User Confirmation Checklist

**System Target:** CLOTHERP — Cloth Enterprise Resource Planning System  
**Audit Target:** `d:\Cloth-ERP`  
**Evaluation Scope:** Final Year BCA (Honours) Capstone Project Documentation  
**Date of Audit:** October 2026  
**Auditor:** Senior Software Analyst & QA Verification Specialist  

---

## 1. Executive Summary

In strict compliance with academic integrity standards and Phase 4 Accuracy Rules, this document catalogues all missing institutional details, unverified technical claims, code boundaries, and items that require user confirmation or manual input prior to official college submission and project viva defense.

---

## 2. Personal & Institutional Information Requiring User Confirmation

The following fields cannot be determined from the source code and are preserved as editable placeholders across the generated reports:

| Item # | Placeholder in Documentation | Current Placeholder Value | Source / Context | Required Action from Student |
|:---:|---|---|---|---|
| **1** | Student Full Name | `Gounder Sumit Nandkumar` | Verified in previous report builder scripts | Confirm official university registration spelling |
| **2** | Student University Roll Number | `[Roll Number: Editable / Enter Roll No]` | Title Page, Certificate, Declaration | Enter official Gujarat University examination roll number |
| **3** | Date of Submission | `[Date: Editable / / 2026]` | Certificate, Title Page | Enter exact date of formal submission to Navgujarat BCA College |
| **4** | Project Guide Details | `Prof. Anjali Nimavat`, Assistant Professor | Certificate, Acknowledgement | Verified from college template |
| **5** | Principal In-Charge Details | `Prof. DevrajSinh Jadav`, Principal In-Charge | Certificate, Acknowledgement | Verified from college template |
| **6** | External Examiner Signature | `[External Examiner, Gujarat University]` | Certificate | Left blank for examination day signature and university seal |
| **7** | Academic Year | `2026–2027` | Title Page, Certificate | Verified from template |
| **8** | College & University Affiliation | Navgujarat BCA College, Gandhinagar (Affiliated to Gujarat University, Ahmedabad) | Title Page, Certificate | Verified from template |

---

## 3. Technical Boundaries & Codebase Architecture Disclosures

The following architectural realities have been verified through forensic inspection of `d:\Cloth-ERP` and must not be misrepresented during the project viva:

### 3.1 Web Server Host Architecture
- **Verified Codebase Reality:** The ASP.NET Core server (`Program.cs`) is a 17-line static file host targeting .NET 10.0 (`net10.0`). It utilizes `app.UseDefaultFiles()` pointing to `index.html` and `app.UseStaticFiles()` to serve HTML, CSS, and JavaScript assets.
- **Architectural Boundary:** There are **NO C# ASP.NET Core MVC Controllers, NO Razor Pages (`.cshtml`), NO Web API controller classes, and NO server-side request pipelines.**
- **Viva Defense Guidance:** The student should explain that the current release is an advanced, decoupled client-tier ERP prototype hosted on a lightweight Kestrel web server, designed to validate complex garment variant workflows prior to building server REST API microservices.

### 3.2 Database Engine & Persistence Realities
- **Verified Codebase Reality:** All data persistence is handled client-side using the browser's Web Storage API (`window.localStorage`) across 60 domain collections prefixed with `clotherp_`.
- **Architectural Boundary:** There is **NO Microsoft SQL Server, MySQL, SQLite, or PostgreSQL database engine connected.** There are **NO Entity Framework Core DbContext classes, LINQ queries, or database migrations active in the current project.**
- **Viva Defense Guidance:** Do not claim that an active SQL database is currently running. Present the provided relational SQL schema (Section 12 of the report) as the **planned production migration architecture**, and highlight the elegance of the client-side Store/Service layer pattern (`*Store.js` and `*Service.js`).

### 3.3 Security & Role-Based Access Control Realities
- **Verified Codebase Reality:** User authentication (`authService.js`), route redirection (`authGuard.js`), and role gating (`permissions.js`) execute entirely within the browser's JavaScript runtime.
- **Architectural Boundary:** The system does not currently utilize ASP.NET Core Identity, PBKDF2 server-side password hashing, or signed JSON Web Tokens (JWT).
- **Viva Defense Guidance:** Acknowledge this as a client-side prototype boundary and explain how server-side JWT authentication with HTTP-only cookies represents the next evolution in the production roadmap.

---

## 4. Inaccessible, Omitted, or Non-Existent Project Files

| File / Component | Expected Location | Actual Status in Codebase | Impact on System | Recommended Resolution / Note |
|---|---|---|---|---|
| **Solution File (`.sln`)** | `d:\Cloth-ERP\ClothERP.sln` | **Not Present** | None; `dotnet build` executes directly against `ClothERP.csproj` | A solution file is optional for single-project repositories. |
| **`appsettings.json`** | `d:\Cloth-ERP\appsettings.json` | **Not Present** | None; static file host requires no external JSON config | Server configuration is handled in `Properties/launchSettings.json`. |
| **C# Entity Models** | `d:\Cloth-ERP\Models\*.cs` | **Not Present** | Data models exist as JavaScript objects in `assets/js/services/` | Include proposed C# entity classes in future enhancement section. |
| **C# API Controllers** | `d:\Cloth-ERP\Controllers\*.cs` | **Not Present** | Client services directly manipulate `localStorage` | Fully documented in Limitations and Future Enhancements. |
| **C# DbContext** | `d:\Cloth-ERP\Data\ClothDbContext.cs` | **Not Present** | Data access handled by client-side `*Store.js` modules | Fully documented in Architecture Analysis. |

---

## 5. Application Screenshot Inventory & Coverage Status

### 5.1 Verified Production Screenshots (Available in Codebase)
The following 20 high-resolution screens (1440x900 PNG) are verified and present in `Documentation/assets/screenshots/`:
1. `01_index.png` — Master Public Landing Page
2. `02_login.png` — Authentication Portal & 1-Click Role Switcher
3. `03_dashboard.png` — Executive Dashboard & Live KPI Cards
4. `04_products.png` — Apparel Catalog Grid & Search Filters
5. `17_add_product.png` — Multi-Step Product Wizard & Variant Matrix Builder
6. `05_inventory.png` — Variant-Level Inventory Dashboard & Stock Balances
7. `06_sales.png` — Sales Orders Hub & Lifecycle Tracker
8. `07_purchases.png` — Procurement Orders & Vendor Commitment Summary
9. `08_customers.png` — Customer Directory & CRM Profile Management
10. `09_suppliers.png` — Supplier Vendor Records & Payment Terms
11. `10_estimates.png` — Sales Quotations & 1-Click PO Conversion
12. `11_reports.png` — Categorized Enterprise Reports Hub
13. `12_manufacturing.png` — Garment Manufacturing Operations Dashboard
14. `13_accounting.png` — Double-Entry Financial Management Hub
15. `18_journal_entries.png` — Double-Entry Journal Voucher Builder
16. `14_crm.png` — CRM Operations & Deal Conversion Console
17. `20_pipeline.png` — Visual Kanban Sales Deal Pipeline
18. `15_branches.png` — Multi-Branch Corporate Topology Directory
19. `19_transfers.png` — Inter-Depot Stock Consignment Transfers
20. `16_super_admin.png` — SaaS Platform Administration & Quota Gauges

### 5.2 Auxiliary Interfaces Not Individually Captured as PNGs
The codebase contains an additional 84 operational HTML templates that function seamlessly in code but do not have standalone PNG captures in the `Documentation/assets/screenshots/` folder. Notable examples include:
- `cash-bank.html` (Cash drawers and bank accounts)
- `expenses.html` (Operating expense vouchers)
- `customer-ledger.html` (Customer statement of accounts)
- `supplier-ledger.html` (Supplier payables statement)
- `boms.html` (Bill of Materials recipe directory)
- `job-workers.html` (Outsource contractor directory)
- `purchase-shipment-tracking.html` (Freight milestone tracking timeline)
- `customer-tracking.html` (Public order tracking timeline)
- `system-logs.html` (Security audit event logs)

*Note:* The 20 primary screenshots currently captured provide complete, comprehensive visual evidence covering all major academic requirements for the project report.

---

## 6. Pre-Submission Checklist for Student

Prior to binding and submitting the project report to Navgujarat BCA College and Gujarat University:

- [ ] **Step 1:** Replace `[Roll Number: Editable / Enter Roll No]` on the Title Page and Declaration with your official university roll number.
- [ ] **Step 2:** Replace `[Date: Editable / / 2026]` on the Certificate with the formal submission date.
- [ ] **Step 3:** Print the complete document on A4 executive bond paper (single-sided or double-sided as per departmental guidelines).
- [ ] **Step 4:** Secure the physical signature of Project Guide **Prof. Anjali Nimavat**.
- [ ] **Step 5:** Secure the physical signature and official college seal of Principal In-Charge **Prof. DevrajSinh Jadav**.
- [ ] **Step 6:** Ensure the project runs smoothly on your demonstration laptop (`dotnet run` on port 5000) for the viva presentation.
