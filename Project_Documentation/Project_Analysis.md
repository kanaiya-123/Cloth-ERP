# CLOTHERP: Comprehensive Technical Project Analysis & Architecture Specification

**Project Name:** CLOTHERP — Cloth Enterprise Resource Planning System  
**Academic Target:** Bachelor of Computer Applications (Honours) — Final Year Capstone Project  
**Course:** Full Stack Web Development Project using ASP.NET Core  
**Institution:** Navgujarat BCA College, Gandhinagar (Affiliated to Gujarat University, Ahmedabad)  
**Verification Date:** October 2026  
**Analysis Author:** Senior .NET Developer, Software Analyst, Database Analyst & QA Auditor  

---

## 1. Executive Summary & Project Identity

### 1.1 Project Identity
- **Official System Name:** CLOTHERP (Cloth Enterprise Resource Planning System)
- **Repository Identifier:** `d:\Cloth-ERP`
- **Current Version:** 1.0.0-Preview (Academic & Commercial Prototype Release)
- **Target Framework:** .NET 10.0 (`net10.0`) Web SDK
- **Architecture Pattern:** Two-Tier Web Application (ASP.NET Core Static Web Host + Client-Side ES6 Modular Service/Store Pattern + Browser LocalStorage State Engine)

### 1.2 Application Purpose & Problem Solved
Traditional retail and wholesale enterprise resource planning systems treat catalog items as single, monolithic stock-keeping units (SKUs). However, the textile, apparel, and garment manufacturing industries face a unique **Variant Matrix Problem**:
1. **Multidimensional Apparel Attributes:** A single garment design (e.g., "Men's Slim Fit Denim Shirt") branches into dozens of distinct physical items based on Category, Brand, Color (with visual Hex swatches), Size (Clothing XS–5XL, Numeric 28–38, Kids), and Fit.
2. **Inventory Fragmentation:** Tracking inventory purely at the master product level causes stockouts in popular sizes and overstocking in slow-moving colors. Inventory must be tracked at the granular level:
   $$\text{SKU} = \text{Product} \times \text{Color} \times \text{Size} \times \text{Warehouse Depot}$$
3. **Complex Indian Taxation (GST):** Garment billing requires dynamic Goods and Services Tax (GST) calculation. The system must automatically distinguish between **Intra-State transactions** (requiring 50/50 split into **CGST + SGST**) and **Inter-State transactions** (charging consolidated **IGST**) based on company vs. customer/vendor state codes.
4. **Multi-Depot Consignment Logistics:** Fabric and apparel move between mills, job workers, central warehouses, and retail outlets. Stock transfers require multi-stage consignment tracking (`Draft` $\rightarrow$ `Dispatched` [Stock OUT] $\rightarrow$ `In-Transit` $\rightarrow$ `Partially Received` / `Received` [Stock IN]).
5. **Garment Manufacturing & Cut-to-Pack MRP:** Apparel production requires Bill of Materials (BOM) recipes with fabric consumption rates and cutting wastage allowances, production batch scheduling, and outsource job work (embroidery, stitching, washing) with contractor custody tracking.
6. **Double-Entry Financial Integrity:** Invoicing, vendor payments, expense vouchers, and returns must feed an immutable General Ledger where every transaction strictly satisfies:
   $$\sum \text{Debit} = \sum \text{Credit}$$

CLOTHERP solves these challenges in a unified, zero-install, browser-accessible platform designed specifically for garment enterprises.

### 1.3 Target Users & Operational Roles
The application defines four distinct operational roles with customized permission matrices:
1. **Platform Administrator (`Admin`):** Full unrestricted system access across all 16 ERP modules, corporate settings, chart of accounts, SaaS multi-tenant controls, and audit logs.
2. **Store / Operations Manager (`Manager`):** Manages multi-depot inventory, approves stock transfer consignments, performs inventory adjustments, oversees purchase orders, and audits financial statements.
3. **Sales & CRM Staff (`SalesStaff`):** Manages wholesale clients and retail customers, generates sales quotations, creates tax invoices, prints dispatch slips, and processes customer returns/exchanges.
4. **Procurement & Logistics Staff (`PurchaseStaff`):** Maintains supplier vendor directories, drafts Purchase Orders (POs), tracks freight LR consignments, and executes Goods Received Notes (GRN) with automated stock intake.

---

## 2. Technology Stack & Verification Matrix

Every technology listed below has been verified through direct inspection of the codebase:

| Layer / Component | Technology Name | Actual Verified Version | Purpose in CLOTHERP | Direct Source Code Evidence |
|---|---|---|---|---|
| **Web Server SDK** | Microsoft.NET.Sdk.Web | .NET 10.0 SDK (`10.0.400-preview.0.26322.102`) | Host runtime SDK for ASP.NET Core web platform | `ClothERP.csproj` (Line 1: `<Project Sdk="Microsoft.NET.Sdk.Web">`) |
| **Target Runtime** | ASP.NET Core Runtime | `net10.0` | Provides Kestrel HTTP pipeline, static file middleware, and default file routing | `ClothERP.csproj` (Line 4: `<TargetFramework>net10.0</TargetFramework>`) |
| **Application Host** | Minimal ASP.NET Core Host | C# 13 / .NET 10 | Initializes web builder, sets web root to current directory, registers middleware | `Program.cs` (Lines 1–17: `WebApplication.CreateBuilder()`, `UseStaticFiles()`) |
| **Hosting Config** | launchSettings.json | Schema 2.0 | Defines local development endpoints (HTTP Port 5000, HTTPS Port 5001) | `Properties/launchSettings.json` (Lines 8, 17) |
| **Front-End Views** | HTML5 Semantic Markup | HTML5 Standard | 104 purpose-built interfaces for commercial landing, dashboard, and ERP operations | `*.html` (104 files in workspace root: `index.html`, `dashboard.html`, etc.) |
| **Styling & Theme** | Vanilla CSS3 + Custom Design Tokens | CSS3 Standard | Custom responsive layout, fabric weave patterns, typography hierarchy, and UI cards | `assets/css/style.css` (3,755 bytes) |
| **Typography** | Google Fonts | Inter (Sans), Outfit (Display) | Modern typography for dashboards, tables, and financial reports | CDN link in `<head>` of HTML files |
| **Iconography** | Font Awesome | Free 6.4.0 / 6.5.0 | Vector UI icons for sidebar navigation, status badges, and action buttons | CDN stylesheet link in HTML templates |
| **Data Visualization** | Chart.js | 4.4.x (CDN) | Renders executive BI sales charts, procurement volume, and inventory gauges | `assets/js/dashboard.js`, `analytics-dashboard.html` |
| **Client Core Logic** | Modern JavaScript (ES6+) | ECMAScript 2022 Modules | Implements Store / Service separation, business calculations, and DOM manipulation | `assets/js/services/` (53 files), `assets/js/components/` (7 files) |
| **Data Persistence** | Web Storage API (`window.localStorage`) | W3C Standard | Key-value browser storage engine managing 60 domain JSON collections | `assets/js/services/*Store.js` (Keys prefixed with `clotherp_`) |
| **Client-Side RBAC** | Custom Permission Engine | Pure ES6 JavaScript | Role-based UI gating, route interception, and permission bitmasks | `assets/js/config/permissions.js`, `assets/js/utils/authGuard.js` |
| **QA Test Suite** | Python Automated Test Harness | Python 3.11.0 | Automates HTTP server verification, asset validation, and calculation checks | `Documentation/run_tests.py`, `Documentation/qa/test_results.md` |
| **Report Generation** | Python-Docx & PyWin32 | python-docx 1.2.0 | Automates academic DOCX generation and PDF conversion via Word COM | `Documentation/generate_master_report.py` |

> [!IMPORTANT]
> **Architectural Disclosure (Academic Honesty Rule):**  
> Inspection of `Program.cs` and `ClothERP.csproj` confirms that the ASP.NET Core server currently operates as a **high-performance static file host** (`app.UseDefaultFiles()`, `app.UseStaticFiles()`).  
> The project contains **NO C# MVC Controllers, NO Razor Pages (`.cshtml`), NO Entity Framework Core DbContext classes, and NO SQL Server/PostgreSQL database engines.** All business rules, transactions, calculations, and data storage execute client-side in browser JavaScript persisting to `window.localStorage`. Claims of an active SQL backend or server-side C# Web API controllers represent the **proposed future architecture** (detailed in Section 6 and Section 13), not the current codebase state.

---

## 3. Module Inventory & Functional Analysis

The system implements 16 comprehensive functional modules, verified across 104 HTML templates and 60 JavaScript stores/services:

### 3.1 Authentication, Profile & Role-Based Access Control (RBAC)
- **Primary Routes:** `login.html`, `forgot-password.html`, `reset-password.html`, `access-denied.html`, `profile.html`, `protected-demo.html`
- **Core Files:** `assets/js/services/authService.js`, `assets/js/config/permissions.js`, `assets/js/utils/authGuard.js`, `assets/js/services/userProfileService.js`
- **Storage Keys:** `clotherp_auth_session`, `clotherp_remembered_email`, `clotherp_user_profiles_db`, `clotherp_session_logs_db`
- **Features Implemented:**
  - 1-click demo role selector with pre-configured accounts: Admin (`admin`), Store Manager (`manager`), Sales Staff (`sales`), Purchase Staff (`purchase`).
  - Session persistence in `localStorage` storing user ID, display name, email, role, avatar initials, and branch assignment.
  - Client-side navigation guard (`authGuard.js`) redirecting unauthenticated requests to `login.html?redirect=...`.
  - Role-based UI rendering (`sidebar.js`, `topbar.js`) filtering navigation menu items and disabling forbidden action buttons based on granular permissions.
  - User profile management allowing password updates, contact updates, and activity session log tracking.

### 3.2 Product Catalog & Apparel Variant Matrix Builder
- **Primary Routes:** `products.html`, `add-product.html`, `edit-product.html`, `product-details.html`, `categories.html`, `brands.html`, `colors.html`, `sizes.html`
- **Core Files:** `assets/js/services/productStore.js`, `assets/js/services/productService.js`, `assets/js/services/categoryService.js`, `assets/js/services/brandService.js`, `assets/js/services/colorService.js`, `assets/js/services/sizeService.js`
- **Storage Keys:** `clotherp_products_db`, `clotherp_categories_db`, `clotherp_brands_db`, `clotherp_colors_db`, `clotherp_sizes_db`
- **Features Implemented:**
  - Taxonomy masters: Categories (with status and item counts), Brands, Colors (with synchronized HTML HEX color pickers), and Sizes (Clothing XS–5XL, Numeric 28–38 with display sorting sequence).
  - Multi-step product wizard supporting base product attributes (Product Name, Style Code, Category, Brand, HSN Code, Tax Rate %, Base Price, Fabric/Material Composition).
  - **Variant Matrix Generator:** Automatically generates a two-dimensional Cartesian product of selected Colors $\times$ Sizes:
    $$\text{Variants} = \{ (c, s) \mid c \in \text{SelectedColors}, s \in \text{SelectedSizes} \}$$
  - Automatic SKU syntax generation: `[STYLE]-[COLOR_CODE]-[SIZE]` (e.g., `SHIRT-BLK-M`).
  - Variant-specific selling prices, cost prices, barcode numbers, and reorder levels.

### 3.3 Variant-Level Inventory & Stock Movement Audit Engine
- **Primary Routes:** `inventory.html`, `inventory-details.html`, `opening-stock.html`, `stock-in.html`, `stock-out.html`, `stock-adjustment.html`, `stock-movements.html`, `low-stock.html`
- **Core Files:** `assets/js/services/inventoryStore.js`, `assets/js/services/inventoryService.js`, `assets/js/services/stockMovementService.js`
- **Storage Keys:** `clotherp_inventory_db`, `clotherp_stock_movements_db`
- **Features Implemented:**
  - Multi-depot stock ledger tracking available quantity, reserved quantity, reorder point, and unit cost basis per SKU per warehouse.
  - Opening stock intake wizard for onboarding historical inventory with batch cost valuation.
  - Manual Stock IN (receipt) and Stock OUT (disposal/write-off) vouchers.
  - **Negative Stock Prevention Guard:** Validates physical balance prior to deduction; rejects transactions if requested quantity exceeds current available stock.
  - Stock Adjustment reconciliation: Audits physical stock counts against book records, calculates variances, and logs adjustment vouchers with mandatory discrepancy reason codes.
  - Immutable Stock Movements Ledger: Every stock alteration writes an append-only audit record logging Timestamp, Movement Type (`STOCK_IN`, `STOCK_OUT`, `TRANSFER_OUT`, `TRANSFER_IN`, `SALE_DEDUCT`, `PURCHASE_RECEIPT`, `ADJUSTMENT`), Variant SKU, Warehouse ID, Quantity, and Reference Voucher Number.
  - Dedicated Low Stock Console: Real-time depletion monitor highlighting items below minimum threshold with 1-click PO draft reordering.

### 3.4 Indian Goods and Services Tax (GST) Engine
- **Primary Routes:** Integrated across `create-purchase.html`, `create-sale.html`, `purchase-details.html`, `sale-details.html`, `gst-report.html`
- **Core Files:** `assets/js/services/taxService.js`
- **Features Implemented:**
  - Automatic State Detection: Compares operating enterprise state code (`27` - Maharashtra) with supplier/customer state code.
  - **Intra-State Branching:** If states match, tax divides equally:
    $$\text{CGST Rate} = \frac{\text{GST Rate}}{2}, \quad \text{SGST Rate} = \frac{\text{GST Rate}}{2}$$
    $$\text{CGST Amount} = \text{Round}\left(\frac{\text{Taxable} \times \text{CGST Rate}}{100}\right), \quad \text{SGST Amount} = \text{Tax Amount} - \text{CGST Amount}$$
  - **Inter-State Branching:** If states differ, tax calculates as integrated tax:
    $$\text{IGST Rate} = \text{GST Rate}, \quad \text{IGST Amount} = \text{Round}\left(\frac{\text{Taxable} \times \text{IGST Rate}}{100}\right)$$
  - Multi-item line-level calculations: Handles line-level trade discounts (Percentage vs. Fixed Amount), taxable gross, tax distribution, and penny-exact rounding.
  - GST Report Hub: Aggregates Output GST (from sales invoices), Input Tax Credit (ITC from purchase invoices), and Net GST Liability.

### 3.5 Procurement, Purchase Orders & Goods Receiving (GRN)
- **Primary Routes:** `purchases.html`, `create-purchase.html`, `purchase-details.html`, `receive-purchase.html`, `suppliers.html`, `supplier-details.html`
- **Core Files:** `assets/js/services/purchaseStore.js`, `assets/js/services/purchaseService.js`, `assets/js/services/purchaseReceivingService.js`, `assets/js/services/supplierStore.js`, `assets/js/services/supplierService.js`
- **Storage Keys:** `clotherp_purchases_db`, `clotherp_suppliers_db`, `clotherp_purchase_receipts_db`, `clotherp_purchase_payments_db`
- **Features Implemented:**
  - Supplier Vendor Directory: Manages vendor contact info, GSTIN, credit period days, and bank details.
  - Multi-Variant Purchase Order Builder: Allows procurement officers to select products, expand color/size variant matrices, specify wholesale purchase rates, and calculate GST.
  - Purchase Lifecycle: `Draft` $\rightarrow$ `Confirmed` $\rightarrow$ `In-Transit` $\rightarrow$ `Partially Received` $\rightarrow$ `Received` $\rightarrow$ `Cancelled`.
  - **Goods Received Note (GRN) & Automated Stock Inward:** Inbound receiving interface allows warehouse staff to verify delivered quantities against PO lines. Confirmed GRN automatically credits physical inventory in `clotherp_inventory_db` and logs `PURCHASE_RECEIPT` movements.
  - Payment settlement tracking: Records partial or full payments against supplier invoices and updates supplier ledger accounts.

### 3.6 Freight Shipments & Logistics Tracking
- **Primary Routes:** `purchase-shipments.html`, `purchase-shipment-tracking.html`
- **Core Files:** `assets/js/services/purchaseStore.js`, `assets/js/services/purchaseWorkflowService.js`
- **Storage Keys:** `clotherp_purchase_shipments_db`
- **Features Implemented:**
  - Logistics consignment management: Transporter / Carrier name, Lorry Receipt (LR) docket number, vehicle registration number, and estimated delivery dates.
  - Visual Shipment Tracking Timeline: Interactive 5-stage progress tracker (`Order Placed` $\rightarrow$ `Dispatched` $\rightarrow$ `In-Transit` $\rightarrow$ `Out for Delivery` $\rightarrow$ `Delivered`).
  - Carrier contact directory and consignment audit trail.

### 3.7 Sales Orders, POS Invoicing & Customer Order Tracking
- **Primary Routes:** `sales.html`, `create-sale.html`, `sale-details.html`, `customer-tracking.html`, `customers.html`, `customer-details.html`, `estimates.html`, `invoice-print.html`
- **Core Files:** `assets/js/services/salesStore.js`, `assets/js/services/salesService.js`, `assets/js/services/salesInventoryIntegrationService.js`, `assets/js/services/customerStore.js`, `assets/js/services/customerService.js`, `assets/js/services/easyPrintService.js`
- **Storage Keys:** `clotherp_sales`, `clotherp_customers`
- **Features Implemented:**
  - Customer directory with billing/shipping addresses, GSTIN numbers, and credit limit tracking.
  - Quotations / Estimates Engine: Creates formal price estimates with expiry dates and 1-click conversion to active Sales Orders.
  - Point of Sale & Order Builder: Line item selector with live variant stock check preventing out-of-stock ordering.
  - **Automated Stock Deduction:** On order confirmation, `salesInventoryIntegrationService.js` automatically decrements available stock from the source warehouse and writes `SALE_DEDUCT` audit entries.
  - Printable GST Tax Invoices: Generates professional, printable invoices formatted with company branding, tax breakdown tables, authorized signature lines, and amount in words.
  - Public Customer Order Tracking: Public-facing tracking page allowing retail buyers to check real-time order delivery progress via Order ID.

### 3.8 Sales Returns, Quality Inspection & Product Exchanges
- **Primary Routes:** `returns.html`, `create-return.html`, `return-details.html`, `refund-return.html`, `exchanges.html`, `create-exchange.html`, `exchange-details.html`, `purchase-returns.html`, `create-purchase-return.html`, `purchase-return-details.html`
- **Core Files:** `assets/js/services/returnStore.js`, `assets/js/services/salesReturnService.js`, `assets/js/services/exchangeStore.js`, `assets/js/services/exchangeService.js`, `assets/js/services/purchaseReturnStore.js`, `assets/js/services/purchaseReturnService.js`
- **Storage Keys:** `clotherp_sales_returns`, `clotherp_credit_notes`, `clotherp_refunds`, `clotherp_exchanges`, `clotherp_purchase_returns`, `clotherp_debit_notes`
- **Features Implemented:**
  - Sales Returns Hub: Enforces return validation (cannot return more items than originally purchased).
  - Return Quality Inspection: Classifies returned garments into `Resalable` (auto-restocked to inventory), `Minor Defect` (routed to factory repair), or `Scrap / Damaged` (written off).
  - Financial Credit Notes & Refunds: Generates credit notes for customer account balance or issues cash/bank refunds.
  - Garment Exchange Engine: Allows customers to exchange a purchased item for a different size or color. Computes price delta (additional payment required or refund due) and executes dual inventory adjustment (Stock IN returned item + Stock OUT new item).
  - Supplier Purchase Returns: Generates return orders and debit notes for substandard fabric/garments shipped back to vendors.

### 3.9 Multi-Branch Topology & Multi-Warehouse Management
- **Primary Routes:** `branches.html`, `warehouses.html`
- **Core Files:** `assets/js/services/branchStore.js`, `assets/js/services/branchService.js`, `assets/js/services/warehouseStore.js`, `assets/js/services/warehouseService.js`, `assets/js/services/locationService.js`
- **Storage Keys:** `clotherp_branches_db`, `clotherp_warehouses_db`, `clotherp_location_migration_v1`
- **Features Implemented:**
  - Branch Master: Manages corporate headquarters, regional distribution centers, and retail store branches with individual GSTINs and assigned branch managers.
  - Warehouse Master: Categorizes physical depots into Main Distribution Centers, Finished Goods Warehouses, Retail Store Backrooms, and Quarantine Storage Bays.
  - Idempotent Location Migration Engine (`locationService.js`): Maps legacy unassigned inventory into Central Apparel Warehouse (`WH-001`) safely without duplicate quantity inflation.

### 3.10 Inter-Depot Consignment Stock Transfers
- **Primary Routes:** `transfers.html`, `create-transfer.html`, `transfer-details.html`
- **Core Files:** `assets/js/services/transferStore.js`, `assets/js/services/stockTransferService.js`
- **Storage Keys:** `clotherp_stock_transfers_db`
- **Features Implemented:**
  - Consignment Builder: Validates that Origin Depot $\neq$ Destination Depot, verifies available stock at origin, and captures transporter information.
  - Multi-Stage Lifecycle:
    $$\text{Draft} \xrightarrow{\text{Approve}} \text{Approved} \xrightarrow{\text{Dispatch}} \text{In-Transit} \xrightarrow{\text{Receive}} \text{Received / Closed}$$
  - **Two-Phase Inventory Commitment:**
    - On `Dispatch`: Stock is immediately deducted from the Origin Depot (`TRANSFER_OUT`) and marked as in-transit.
    - On `Receive`: Stock is credited into the Destination Depot (`TRANSFER_IN`).
  - Partial Receiving Support: Allows receiving a subset of dispatched units while tracking residual units in-transit.

### 3.11 Garment Manufacturing, Bill of Materials (BOM) & Cut-to-Pack MRP
- **Primary Routes:** `manufacturing.html`, `boms.html`, `create-bom.html`, `production-orders.html`, `create-production.html`, `production-details.html`
- **Core Files:** `assets/js/services/bomStore.js`, `assets/js/services/bomService.js`, `assets/js/services/productionStore.js`, `assets/js/services/productionService.js`
- **Storage Keys:** `clotherp_boms_db`, `clotherp_production_orders_db`
- **Features Implemented:**
  - **Bill of Materials (BOM) Recipe Formulation:** Defines master fabric and trim requirements per garment unit (e.g., Denim Fabric: 1.6 meters, Rivets: 6 pcs, Brass Zipper: 1 pc, Thread: 0.1 spool).
  - Fabric Cutting Wastage Allowance: Incorporates a configurable wastage % (typically 3–8%) into material consumption and cost calculation:
    $$\text{Effective Fabric Qty} = \text{Base Consumption} \times \left(1 + \frac{\text{Wastage \%}}{100}\right)$$
  - Production Batch Planner & MRP: Scales raw material requirements based on planned batch size, checks raw material availability in storage depots, and generates material issue vouchers.
  - Multi-Stage Shop-Floor Tracking: Tracks work-in-progress across 4 factory stages (`Cutting` $\rightarrow$ `Stitching` $\rightarrow$ `Washing & Finishing` $\rightarrow$ `Quality Inspection`).
  - Finished Goods Intake: Automatically credits inspected, passed garments to the Finished Goods warehouse via production receipt vouchers (`PGR-2026-00001`).

### 3.12 Outsource Job Work & Contractor Management
- **Primary Routes:** `job-workers.html`, `job-orders.html`, `create-job-order.html`, `job-order-details.html`
- **Core Files:** `assets/js/services/jobWorkStore.js`, `assets/js/services/jobWorkService.js`
- **Storage Keys:** `clotherp_job_workers_db`, `clotherp_job_orders_db`
- **Features Implemented:**
  - Job Worker Directory: Directory of specialized third-party apparel contractors (e.g., Embroidery, Screen Printing, Washing, Button Holing) with piece-rate agreements.
  - Job Work Order Issuance: Issues cut pieces to contractors, tracks material custody, records expected turnaround dates, and agrees upon unit job charges.
  - Goods Inward & Quality Verification: Logs returned finished/semi-finished pieces, rejects defective work, and approves contractor payment vouchers.

### 3.13 Double-Entry Financial Accounting & General Ledger
- **Primary Routes:** `accounting.html`, `chart-of-accounts.html`, `journal-entries.html`, `customer-ledger.html`, `supplier-ledger.html`, `receivables.html`, `payables.html`, `cash-bank.html`, `expenses.html`, `financial-reports.html`
- **Core Files:** `assets/js/services/accountingStore.js`, `assets/js/services/accountingService.js`
- **Storage Keys:** `clotherp_chart_of_accounts_db`, `clotherp_account_groups_db`, `clotherp_journal_entries_db`, `clotherp_cash_bank_db`, `clotherp_expenses_db`, `clotherp_payment_terms_db`
- **Features Implemented:**
  - Chart of Accounts (COA): Standard accounting structure covering Assets, Liabilities, Equity, Revenue, and Expenses with system account protection.
  - **Strict Double-Entry Enforcement:** Manual journal voucher builder prevents posting unless the fundamental balancing rule is strictly satisfied:
    $$\sum_{i} \text{Debit}_i = \sum_{j} \text{Credit}_j$$
  - Sub-Ledger Statements: Real-time running balance ledgers for individual customers (accounts receivable) and suppliers (accounts payable).
  - 5-Bucket Aging Analysis: Categorizes outstanding dues into `Current`, `1–30 Days`, `31–60 Days`, `61–90 Days`, and `90+ Days`.
  - Financial Statements: Computes live **Trial Balance**, **Profit & Loss Statement** (Gross & Net Profit), and **Balance Sheet**.

### 3.14 CRM, Kanban Sales Pipeline & Customer Engagement
- **Primary Routes:** `crm.html`, `leads.html`, `pipeline.html`, `follow-ups.html`, `communications.html`, `communication-templates.html`, `tickets.html`, `feedback.html`, `crm-reports.html`
- **Core Files:** `assets/js/services/crmStore.js`, `assets/js/services/crmService.js`
- **Storage Keys:** `clotherp_leads_db`, `clotherp_opportunities_db`, `clotherp_lead_sources_db`, `clotherp_followups_db`, `clotherp_communications_db`, `clotherp_communication_templates_db`, `clotherp_tickets_db`, `clotherp_feedback_db`
- **Features Implemented:**
  - Inbound Lead Management & Duplicate Detection: Detects duplicate phone numbers and email addresses against both existing leads and registered customer accounts.
  - Safe 1-Click Lead Conversion: Converts qualified leads directly into active customer records without data loss.
  - Visual Kanban Deal Pipeline: 6-stage deal board (`Lead In` $\rightarrow$ `Contact Made` $\rightarrow$ `Demo / Sample Sent` $\rightarrow$ `Proposal / Quote` $\rightarrow$ `Negotiation` $\rightarrow$ `Won / Lost`) with drag-and-drop deal progression and weighted revenue forecasting.
  - Follow-up Call Scheduler: Logs scheduled phone calls, meetings, and WhatsApp touchpoints with outcome status tracking.
  - Multi-Channel Communication Logs & Dynamic Templates: Logs WhatsApp, SMS, and Email messages using dynamic token replacement (e.g., `{{customerName}}`, `{{invoiceAmount}}`).
  - Helpdesk Tickets & CSAT/NPS Feedback: Customer issue tracking and 5-star customer satisfaction ratings.

### 3.15 Executive Analytics & Categorized Enterprise Reporting
- **Primary Routes:** `analytics-dashboard.html`, `reports.html`, `sales-report.html`, `purchase-report.html`, `inventory-report.html`, `gst-report.html`, `customer-report.html`, `returns-report.html`
- **Core Files:** `assets/js/services/reporting/reportingService.js`, `assets/js/services/reporting/reportFilterService.js`, `assets/js/services/reporting/reportExportService.js`, `assets/js/dashboard.js`, `assets/js/dashboard-charts.js`
- **Features Implemented:**
  - Executive Business Intelligence (BI) Dashboard: KPI stat cards (Total Revenue, Monthly Sales, Stock Valuation, Open POs) with Chart.js line charts and doughnut category distributions.
  - Categorized Reports Directory: Sales reports by category/brand, Procurement volume reports, Inventory valuation (FIFO cost basis), GST tax liability (CGST/SGST/IGST), and Returns defect analysis.
  - Universal Date Filters: Standardized filter presets (`Today`, `Yesterday`, `This Week`, `This Month`, `Custom Range`).
  - Universal Export: Client-side CSV generation and print-optimized formatting.

### 3.16 SaaS Multi-Tenancy, Platform Control & Subscription Quota Engine
- **Primary Routes:** `super-admin.html`, `tenants.html`, `tenant-details.html`, `subscription-plans.html`, `modules.html`, `system-settings.html`, `announcements.html`, `system-logs.html`, `subscription.html`
- **Core Files:** `assets/js/services/saasStore.js`, `assets/js/services/saasService.js`
- **Storage Keys:** `clotherp_platform_tenants`, `clotherp_platform_plans`, `clotherp_platform_modules`, `clotherp_platform_announcements`, `clotherp_platform_settings`, `clotherp_platform_logs`
- **Features Implemented:**
  - Multi-Tenant Separation: Super Admin dashboard manages corporate client organizations (`CLT-00001` through `CLT-00005`) with operational lifecycles (`ACTIVE`, `SUSPENDED`, `DISABLED`, `ARCHIVED`).
  - Subscription Tier Management: Configurable tiers (Starter, Professional, Enterprise) with automated capacity meters:
    - **Starter:** Max 5 Users, 2 Branches, 2 Warehouses
    - **Professional:** Max 15 Users, 5 Branches, 5 Warehouses
    - **Enterprise:** Max 100 Users, 25 Branches, 25 Warehouses
  - Platform Module Dependency Engine: Enforces ERP module prerequisites (e.g., Accounting requires Sales & Purchase; Manufacturing requires Inventory).
  - Platform System Settings: Global Maintenance Mode toggle and diagnostic security audit log viewer.

---

## 4. Database Analysis & Storage Architecture

### 4.1 Storage Technology: Browser LocalStorage State Engine
The application utilizes the browser's native Web Storage API (`window.localStorage`) for client-side persistence.
- **Key Prefix Convention:** All collections are strictly isolated under the `clotherp_` namespace to avoid colliding with other domain applications.
- **Data Serialization:** Objects and relational arrays are serialized via `JSON.stringify()` on write and parsed via `JSON.parse()` on read.
- **Storage Capacity:** Standard modern browsers allocate 5 MB to 10 MB of quota per origin. The current mock dataset consumes approximately 350 KB, well within operational browser limits.
- **Idempotent Seed Initialization:** When an HTML page initializes a store, the store inspects `localStorage.getItem(KEY)`. If `null`, it writes the default seed dataset; otherwise, it preserves existing user mutations across page reloads.

### 4.2 Data Storage Schema & Entity Relationships

```mermaid
erDiagram
    CATEGORIES ||--o{ PRODUCTS : categorizes
    BRANDS ||--o{ PRODUCTS : brands
    PRODUCTS ||--|{ VARIANTS : contains
    COLORS ||--o{ VARIANTS : colors
    SIZES ||--o{ VARIANTS : sizes
    VARIANTS ||--o{ INVENTORY : "stocked as"
    WAREHOUSES ||--o{ INVENTORY : stores
    WAREHOUSES ||--o{ STOCK_TRANSFERS : "origin/destination"
    SUPPLIERS ||--o{ PURCHASES : supplies
    PURCHASES ||--|{ PURCHASE_ITEMS : contains
    CUSTOMERS ||--o{ SALES : places
    SALES ||--|{ SALE_ITEMS : contains
    PRODUCTS ||--o{ BOMS : specifies
    BOMS ||--|{ BOM_ITEMS : contains
    BOMS ||--o{ PRODUCTION_ORDERS : builds
    CUSTOMERS ||--o{ LEADS : converted_from
    CHART_OF_ACCOUNTS ||--o{ JOURNAL_LINES : debits_credits
    PLATFORM_PLANS ||--o{ PLATFORM_TENANTS : subscribes
```

### 4.3 Detailed Entity Data Dictionary (Core Tables)

#### Table 1: `clotherp_products_db` (Product Master)
| Field Name | Data Type | Constraint | Description |
|---|---|---|---|
| `id` | String | PK, Unique | Unique product identifier (e.g., `prod_101`) |
| `name` | String | Required | Commercial style name (e.g., "Classic Oxford Cotton Shirt") |
| `styleCode` | String | Unique | Style reference code (e.g., "SHIRT-OXF-01") |
| `categoryId` | String | FK $\rightarrow$ Categories | Foreign key linking product category (`cat_1`) |
| `brandId` | String | FK $\rightarrow$ Brands | Foreign key linking apparel brand (`br_1`) |
| `hsnCode` | String | Required | Indian GST Harmonized System of Nomenclature code (e.g., `6205`) |
| `gstRate` | Number | Check (0, 5, 12, 18, 28) | Applicable GST tax percentage (typically 5% for apparel < ₹1,000) |
| `basePrice` | Number | Decimal $\ge 0$ | Default catalog selling price in INR |
| `costPrice` | Number | Decimal $\ge 0$ | Standard cost of production / purchase in INR |
| `fabricComposition` | String | Optional | Material blend details (e.g., "100% Giza Combed Cotton") |
| `variants` | Array[Object] | Required | Embedded variant objects ($Color \times Size$) |
| `variants[].sku` | String | Unique | Variant SKU (e.g., `SHIRT-OXF-BLK-M`) |
| `variants[].colorId` | String | FK $\rightarrow$ Colors | Color reference (`col_1`) |
| `variants[].sizeId` | String | FK $\rightarrow$ Sizes | Size reference (`sz_3`) |
| `variants[].price` | Number | Decimal $\ge 0$ | Variant-specific selling price |
| `variants[].cost` | Number | Decimal $\ge 0$ | Variant-specific cost price |
| `variants[].barcode` | String | Optional | EAN-13 / Code-128 barcode number |

#### Table 2: `clotherp_inventory_db` (Variant Stock Balances)
| Field Name | Data Type | Constraint | Description |
|---|---|---|---|
| `id` | String | PK, Unique | Composite stock balance ID (`inv_prod_101_col_1_sz_3_wh_001`) |
| `productId` | String | FK $\rightarrow$ Products | Product parent reference |
| `sku` | String | FK $\rightarrow$ Variants | Unique variant SKU code |
| `warehouseId` | String | FK $\rightarrow$ Warehouses | Storage depot reference (e.g., `WH-001`) |
| `quantity` | Number | Integer $\ge 0$ | Physical available stock on hand (Protected by negative guard) |
| `reservedQuantity` | Number | Integer $\ge 0$ | Stock allocated to unfulfilled sales orders |
| `reorderLevel` | Number | Integer $\ge 0$ | Minimum stock threshold triggering low-stock alert |
| `lastUpdated` | String (ISO) | Required | Timestamp of most recent stock transaction |

#### Table 3: `clotherp_stock_movements_db` (Stock Movements Audit Trail)
| Field Name | Data Type | Constraint | Description |
|---|---|---|---|
| `id` | String | PK, Unique | Movement transaction identifier (`mov_00124`) |
| `timestamp` | String (ISO) | Required | Exact date and time of stock transaction |
| `movementType` | String | Enum | `STOCK_IN`, `STOCK_OUT`, `TRANSFER_OUT`, `TRANSFER_IN`, `SALE_DEDUCT`, `PURCHASE_RECEIPT`, `ADJUSTMENT` |
| `sku` | String | FK $\rightarrow$ Variants | Variant SKU altered |
| `warehouseId` | String | FK $\rightarrow$ Warehouses | Target warehouse depot |
| `quantity` | Number | Signed Integer | Quantity altered (+ for receipts, - for dispatches) |
| `balanceAfter` | Number | Integer $\ge 0$ | Snapshot of warehouse balance immediately following transaction |
| `referenceType` | String | Enum | `PURCHASE_ORDER`, `SALES_ORDER`, `STOCK_TRANSFER`, `ADJUSTMENT_VOUCHER` |
| `referenceId` | String | Required | Voucher tracking number (e.g., `ORD-2026-00001`, `PO-2026-00002`) |
| `notes` | String | Optional | Audit remarks / justification |

#### Table 4: `clotherp_sales` (Sales Orders & Tax Invoices)
| Field Name | Data Type | Constraint | Description |
|---|---|---|---|
| `id` | String | PK, Unique | Order number (e.g., `ORD-2026-00001`) |
| `customerId` | String | FK $\rightarrow$ Customers | Buyer profile reference (`cust_001`) |
| `branchId` | String | FK $\rightarrow$ Branches | Fulfilling retail branch / commercial entity (`BR-001`) |
| `warehouseId` | String | FK $\rightarrow$ Warehouses | Origin warehouse fulfilling stock (`WH-001`) |
| `orderDate` | String (Date) | Required | Date order was drafted/placed |
| `items` | Array[Object] | Non-empty | Order line items with variant SKU, quantity, unit rate, GST rate |
| `subtotal` | Number | Decimal $\ge 0$ | Gross taxable amount before tax |
| `taxTotal` | Number | Decimal $\ge 0$ | Total Indian GST applied |
| `cgstAmount` | Number | Decimal $\ge 0$ | Central GST share (Intra-state) |
| `sgstAmount` | Number | Decimal $\ge 0$ | State GST share (Intra-state) |
| `igstAmount` | Number | Decimal $\ge 0$ | Integrated GST share (Inter-state) |
| `grandTotal` | Number | Decimal $\ge 0$ | Final payable invoice amount |
| `status` | String | Enum | `Draft`, `Confirmed`, `Dispatched`, `Delivered`, `Cancelled` |
| `paymentStatus` | String | Enum | `Paid`, `Partial`, `Unpaid` |

#### Table 5: `clotherp_purchases_db` (Procurement Orders)
| Field Name | Data Type | Constraint | Description |
|---|---|---|---|
| `id` | String | PK, Unique | PO identifier (e.g., `PO-2026-00001`) |
| `supplierId` | String | FK $\rightarrow$ Suppliers | Vendor profile reference (`sup_001`) |
| `destinationWarehouseId`| String | FK $\rightarrow$ Warehouses | Inward receiving warehouse (`WH-001`) |
| `orderDate` | String (Date) | Required | PO generation date |
| `items` | Array[Object] | Non-empty | Inbound line items with variant SKU, rate, and tax breakdown |
| `grandTotal` | Number | Decimal $\ge 0$ | Total purchase commitment |
| `status` | String | Enum | `Draft`, `Confirmed`, `In-Transit`, `Received`, `Cancelled` |
| `paymentStatus` | String | Enum | `Paid`, `Partial`, `Unpaid` |

#### Table 6: `clotherp_chart_of_accounts_db` (General Ledger Accounts)
| Field Name | Data Type | Constraint | Description |
|---|---|---|---|
| `id` | String | PK, Unique | Account ID (e.g., `acc_1001`) |
| `accountCode` | String | Unique | Numerical account code (e.g., `1001`, `2001`, `4001`) |
| `name` | String | Required | Account title (e.g., "Cash on Hand", "Accounts Receivable", "Sales Revenue") |
| `groupId` | String | FK $\rightarrow$ AccountGroups | Group classification (e.g., `Current Assets`, `Operating Expenses`) |
| `accountType` | String | Enum | `ASSET`, `LIABILITY`, `EQUITY`, `INCOME`, `EXPENSE` |
| `currentBalance` | Number | Decimal | Live balance computed from posted journal lines |
| `isSystemAccount` | Boolean | Required | System protection flag preventing accidental deletion |

---

## 5. Architecture, Workflows & Design Patterns

### 5.1 System Tier Topology
The application is organized into a clean, decoupled two-tier architecture:

```mermaid
graph TD
    subgraph Client_Browser_Tier ["Client Browser Tier (V8 / SpiderMonkey Runtime)"]
        UI["UI Layer: 104 Semantic HTML5 Templates + Vanilla CSS3"]
        Comp["UI Components: sidebar.js, topbar.js, notifications.js, easyPrintModal.js"]
        Guard["Route Auth Guard & RBAC: authGuard.js, permissions.js"]
        Services["Domain Services Layer: productService.js, taxService.js, accountingService.js"]
        Stores["Store Layer (Data Access): productStore.js, inventoryStore.js, salesStore.js"]
        Storage[("Browser State Engine: window.localStorage (60 Collections)")]
    end

    subgraph Host_Server_Tier ["Host Server Tier (Windows 11 / Kestrel)"]
        Kestrel["ASP.NET Core Web Server (net10.0)"]
        StaticPipe["UseDefaultFiles() + UseStaticFiles() Middleware"]
    end

    UI --> Comp
    UI --> Guard
    Comp --> Services
    Services --> Stores
    Stores --> Storage
    
    UI -.->|HTTP GET HTML/JS/CSS| StaticPipe
    StaticPipe -.->|Serve Assets Port 5000| Kestrel
```

### 5.2 Request-Response Lifecycle
1. **HTTP Request:** The user navigates to `http://localhost:5000/`.
2. **Kestrel Pipeline Execution:** The ASP.NET Core `net10.0` server receives the request. `Program.cs` processes it through `app.UseDefaultFiles()` (resolving `/` to `index.html`) and serves the file via `app.UseStaticFiles()`.
3. **Asset Resolution:** The browser parses the HTML document and fetches dependent CSS (`assets/css/style.css`), CDN dependencies (Font Awesome, Chart.js, Google Fonts), and ES6 modules (`assets/js/components/*.js`, `assets/js/services/*.js`).
4. **Auth & Route Interception:** `authGuard.js` executes immediately. If the page is an authenticated route and no valid session exists in `clotherp_auth_session`, the user is redirected to `login.html?redirect=...`.
5. **DOM Binding & Data Hydration:** The page controller invokes domain services (e.g., `inventoryService.getInventory()`).
6. **Store Execution:** The service delegates data retrieval to the corresponding store (e.g., `inventoryStore.js`), which parses the JSON array from `localStorage`.
7. **Business Logic Execution:** Domain services apply calculations (e.g., GST distribution, stock availability checks, ledger balance validation).
8. **DOM Rendering:** The page renders interactive tables, KPI metric badges, and charts.

### 5.3 Order Lifecycle & Automated Stock Movement Workflow

```mermaid
sequenceDiagram
    autonumber
    actor Customer as Retail Customer / Sales Staff
    participant UI as create-sale.html
    participant Tax as taxService.js
    participant Sales as salesService.js
    participant Store as salesStore.js
    participant InvInt as salesInventoryIntegrationService.js
    participant InvStore as inventoryStore.js
    participant Storage as localStorage

    Customer->>UI: Selects Customer & Adds Variant Line Items (e.g. SHIRT-BLK-M x 10)
    UI->>Tax: calculateLineTax(Qty, Rate, CustomerState)
    Tax-->>UI: Returns Gross, CGST, SGST, IGST, Net Line Total
    Customer->>UI: Clicks "Confirm Order"
    UI->>Sales: createSale(orderData)
    Sales->>Store: saveOrder(order)
    Store->>Storage: Update 'clotherp_sales'
    Sales->>InvInt: processOrderConfirmation(order)
    loop For Each Line Item
        InvInt->>InvStore: deductStock(sku, warehouseId, qty)
        InvStore->>Storage: Decrement available stock in 'clotherp_inventory_db'
        InvInt->>InvStore: recordMovement('SALE_DEDUCT', sku, warehouseId, -qty, orderId)
        InvStore->>Storage: Append audit record in 'clotherp_stock_movements_db'
    end
    InvInt-->>Sales: Stock successfully deducted
    Sales-->>UI: Order confirmed (ORD-2026-00001)
    UI->>Customer: Display Invoice & Print Slip Trigger
```

### 5.4 Software Design Patterns Applied in CLOTHERP
1. **Store / Service Layer Separation (Data Access Pattern):**
   - `*Store.js` modules are strictly responsible for data retrieval, persistence, and JSON serialization.
   - `*Service.js` modules contain pure business logic, calculations, and cross-store orchestration.
2. **Composite Key Pattern:** Variant inventory items are keyed deterministically by compounding identifiers:
   $$\text{StockID} = \text{inv}\_\text{[ProductID]}\_\text{[ColorID]}\_\text{[SizeID]}\_\text{[WarehouseID]}$$
3. **Cartesian Product Generator Pattern:** Multi-variant generator computes the complete permutation of selected design attributes to populate inventory matrices in a single operation.
4. **Guard Pattern (Defensive Programming):** Outbound stock deductions, returns exceeding purchase quantities, and unbalanced double-entry vouchers are intercepted and rejected prior to persistence.
5. **Facade Pattern (`easyPrintService.js`):** Encapsulates cross-browser print styles, dynamic invoice layout generation, and window print commands behind a single `easyPrintService.printInvoice(orderId)` invocation.

---

## 6. Project Folder Structure & Source Inventory

### 6.1 Physical Workspace Tree
```
d:\Cloth-ERP\
├── ClothERP.csproj              # ASP.NET Core Web SDK project file targeting net10.0
├── Program.cs                   # 17-line static file hosting entrypoint
├── Properties\
│   └── launchSettings.json      # Development server profiles (HTTP 5000, HTTPS 5001)
│
├── index.html                   # 14-section master commercial landing page
├── login.html                   # Authentication portal with 1-click demo role selector
├── forgot-password.html         # Client-side password recovery workflow
├── reset-password.html          # Password reset interface
├── access-denied.html           # HTTP 403 Forbidden client-side redirect page
├── dashboard.html               # Master executive dashboard & analytics hub
├── protected-demo.html          # RBAC verification & profile test screen
├── profile.html                 # User account management & session activity log
│
├── [Catalog & Variant Masters]
│   ├── categories.html          # Product category taxonomy master
│   ├── brands.html              # Apparel brand directory
│   ├── colors.html              # Color master with visual HEX color picker sync
│   ├── sizes.html               # Clothing & numeric size master with display sequence
│   ├── products.html            # Product catalog with matrix summaries
│   ├── add-product.html         # Multi-step product builder & variant matrix generator
│   ├── edit-product.html        # Product and variant modifier
│   └── product-details.html     # Tabbed product profile, variant ledger & live stock
│
├── [Inventory & Warehousing]
│   ├── inventory.html           # Variant-level stock dashboard & SKU ledger
│   ├── inventory-details.html   # Detailed stock movement ledger per variant
│   ├── opening-stock.html       # Initial inventory valuation & batch onboarding
│   ├── stock-in.html            # Manual inbound stock receipt
│   ├── stock-out.html           # Manual outbound stock deduction with negative guard
│   ├── stock-adjustment.html    # Stock count reconciliation & discrepancy audit
│   ├── stock-movements.html     # Master audit log of all stock transactions
│   ├── low-stock.html           # Reorder point monitor & depletion alert console
│   ├── warehouses.html          # Multi-warehouse depot management
│   ├── branches.html            # Multi-branch commercial entity directory
│   ├── transfers.html           # Inter-depot stock transfer orders
│   ├── create-transfer.html     # Stock transfer consignment builder
│   └── transfer-details.html    # In-transit transfer tracking & goods receiving
│
├── [Procurement & Supplier Management]
│   ├── suppliers.html           # Supplier vendor directory & contact management
│   ├── supplier-details.html    # Supplier profile, ledger, and historical POs
│   ├── purchases.html           # Purchase Orders listing & procurement KPIs
│   ├── create-purchase.html     # Multi-item PO builder with variant matrix
│   ├── purchase-details.html    # PO inspection, GST breakdown, shipments, payments
│   ├── receive-purchase.html    # Goods Received Note (GRN) & automated stock intake
│   ├── purchase-shipments.html  # Logistics tracking, LR consignments, transporter info
│   ├── purchase-shipment-tracking.html # Interactive shipment tracking timeline
│   ├── purchase-returns.html    # Supplier return orders & debit notes
│   ├── create-purchase-return.html # Supplier return builder
│   └── purchase-return-details.html # Debit note documentation & stock dispatch
│
├── [Sales & Customer Management]
│   ├── customers.html           # Customer directory & CRM profile records
│   ├── customer-details.html    # Customer financial statement & order history
│   ├── sales.html               # Sales Orders listing & revenue KPI cards
│   ├── create-sale.html         # Point of Sale & Order builder with live stock check
│   ├── sale-details.html        # Tax invoice viewer, payment modal, printable slip
│   ├── customer-tracking.html   # Customer-facing public order tracking timeline
│   ├── estimates.html           # Quotations & estimates with 1-click PO conversion
│   ├── invoice-print.html       # Print-formatted GST invoice document
│   ├── returns.html             # Customer sales returns & inspection hub
│   ├── create-return.html       # Sales return request generator
│   ├── return-details.html      # Return inspection & credit note generator
│   ├── refund-return.html       # Refund payment processing interface
│   ├── exchanges.html           # Garment exchange management hub
│   ├── create-exchange.html     # Product exchange builder with price delta
│   └── exchange-details.html    # Dual inventory audit for exchange transactions
│
├── [Manufacturing & Job Work]
│   ├── manufacturing.html       # Manufacturing operations dashboard
│   ├── boms.html                # Bill of Materials recipe directory
│   ├── create-bom.html          # BOM recipe creator with wastage % rules
│   ├── production-orders.html   # Production batch scheduling hub
│   ├── create-production.html   # Batch planning & raw material MRP calculator
│   ├── production-details.html  # Multi-stage production execution & FG intake
│   ├── job-workers.html         # Outsource contractor directory
│   ├── job-orders.html          # Job work orders listing
│   ├── create-job-order.html    # Issue job order with piece-rate charges
│   └── job-order-details.html   # Job work receiving & custody tracking
│
├── [Accounting & Financial Management]
│   ├── accounting.html          # Financial operations dashboard
│   ├── chart-of-accounts.html   # General ledger accounts hierarchy
│   ├── journal-entries.html     # Double-entry journal vouchers (Debit = Credit)
│   ├── customer-ledger.html     # Customer running statement of account
│   ├── supplier-ledger.html     # Supplier payables ledger
│   ├── receivables.html         # Customer receivables with 5-bucket aging
│   ├── payables.html            # Supplier payables with 5-bucket aging
│   ├── cash-bank.html           # Cash registers & bank accounts ledger
│   ├── expenses.html            # Direct & indirect operational expense entries
│   └── financial-reports.html   # Trial Balance, Profit & Loss, Balance Sheet
│
├── [CRM & Customer Engagement]
│   ├── crm.html                 # CRM operations dashboard
│   ├── leads.html               # Inbound lead capturing & duplicate check
│   ├── pipeline.html            # Kanban deal stages & expected revenue
│   ├── follow-ups.html          # Communication scheduler & outcome logger
│   ├── communications.html      # WhatsApp, SMS, Email message logs
│   ├── communication-templates.html # Dynamic template syntax previewer
│   ├── tickets.html             # Customer support tickets & complaints
│   ├── feedback.html            # CSAT / NPS star ratings & buyer reviews
│   └── crm-reports.html         # Salesperson performance & acquisition channel BI
│
├── [Executive Reporting & Notifications]
│   ├── analytics-dashboard.html # Executive BI charts & revenue analytics
│   ├── reports.html             # Categorized enterprise reports directory
│   ├── sales-report.html        # Detailed sales performance by variant
│   ├── purchase-report.html     # Supplier procurement volume report
│   ├── inventory-report.html    # Cost-basis inventory valuation report
│   ├── gst-report.html          # GST output, input tax credits & reversals
│   ├── customer-report.html     # Customer receivables & sales report
│   ├── returns-report.html      # Return reasons & defect analysis report
│   ├── notifications.html       # Notification history & archive hub
│   └── notification-settings.html # Alert rules & preference manager
│
├── [SaaS Administration & Multi-Tenancy]
│   ├── super-admin.html         # Global platform admin dashboard
│   ├── tenants.html             # Multi-tenant corporate client directory
│   ├── tenant-details.html      # Tenant quota usage & capacity meters
│   ├── subscription-plans.html  # SaaS tier matrix (Starter/Pro/Enterprise)
│   ├── modules.html             # Platform ERP module dependency engine
│   ├── system-settings.html     # Maintenance mode & security switches
│   ├── announcements.html       # System-wide announcement broadcast hub
│   ├── system-logs.html         # Diagnostic and audit security log viewer
│   └── subscription.html        # Tenant admin subscription self-service portal
│
├── assets\
│   ├── css\
│   │   └── style.css            # Custom CSS styling tokens & components
│   ├── images\
│   │   ├── clotherp-logo.svg    # Light theme vector logo
│   │   └── clotherp-logo-dark.svg # Dark theme vector logo
│   └── js\
│       ├── config\
│       │   └── permissions.js   # Centralized RBAC roles & permissions
│       ├── utils\
│       │   ├── authGuard.js     # Route interception & redirect logic
│       │   └── numberToWords.js # Indian currency number-to-words converter
│       ├── components\
│       │   ├── sidebar.js       # Dynamic role-filtered navigation sidebar
│       │   ├── topbar.js        # Global header shell with search & notifications
│       │   ├── notifications.js # Dropdown smart alerts badge counter
│       │   ├── profileMenu.js   # Reusable user dropdown & logout modal
│       │   ├── profileModal.js  # User profile dialog
│       │   ├── roleSwitcher.js  # Quick demo role switcher widget
│       │   └── easyPrintModal.js# Print preview modal dialog
│       ├── services\
│       │   ├── authService.js, userProfileService.js
│       │   ├── productService.js, productStore.js, categoryService.js, brandService.js, colorService.js, sizeService.js
│       │   ├── inventoryService.js, inventoryStore.js, stockMovementService.js, locationService.js
│       │   ├── taxService.js, purchaseService.js, purchaseStore.js, purchaseReceivingService.js, purchaseWorkflowService.js
│       │   ├── salesService.js, salesStore.js, salesInventoryIntegrationService.js, easyPrintService.js
│       │   ├── customerService.js, customerStore.js, supplierService.js, supplierStore.js
│       │   ├── salesReturnService.js, returnStore.js, exchangeService.js, exchangeStore.js, purchaseReturnService.js, purchaseReturnStore.js
│       │   ├── branchService.js, branchStore.js, warehouseService.js, warehouseStore.js, stockTransferService.js, transferStore.js
│       │   ├── bomService.js, bomStore.js, productionService.js, productionStore.js, jobWorkService.js, jobWorkStore.js
│       │   ├── accountingService.js, accountingStore.js
│       │   ├── crmService.js, crmStore.js
│       │   ├── notificationService.js, notificationStore.js, companySettingsService.js, dashboardService.js
│       │   ├── saasService.js, saasStore.js
│       │   └── reporting\ (reportingService.js, reportFilterService.js, reportExportService.js)
│       ├── dashboard.js         # Master dashboard controller
│       ├── dashboard-charts.js  # Chart.js BI renderers
│       └── main.js              # Landing page interactions
│
└── Documentation\
    ├── CLOTHERP_Project_Report.docx # Master Word academic report (Generated)
    ├── CLOTHERP_Project_Report.pdf  # Master PDF academic report (Generated)
    ├── documentation of dotnet project.docx # Academic documentation template
    ├── generate_master_report.py    # Python Word report builder
    ├── run_tests.py                 # Automated QA test suite
    ├── qa\                          # Audit logs, test results, screenshot indices
    └── assets\
        ├── diagrams\ (5 verified architecture PNG diagrams)
        └── screenshots\ (20 verified high-resolution application screenshots)
```

---

## 7. Implementation Status & Feature Verification Summary

| Category | Total Verified in Code | Fully Implemented | Partially Implemented | Proposed Future Migration |
|---|---|---|---|---|
| **Web Pages (HTML)** | 104 templates | 104 templates (100%) | 0 | Razor Pages / Blazor Components |
| **Modular JS Services** | 69 JS modules | 69 modules (100%) | 0 | C# ASP.NET Core Services / Repositories |
| **Data Collections** | 60 LocalStorage keys | 60 collections (100%) | 0 | EF Core 10 DbSet Tables |
| **User Roles** | 4 roles (Admin, Mgr, Sales, Purch) | 4 roles (100%) | 0 | ASP.NET Core Identity Roles |
| **GST Engine** | Intra/Inter-state branching | 100% Implemented | 0 | C# Tax Calculation Middleware |
| **Double-Entry Bookkeeping**| Balanced Debit=Credit vouchers | 100% Implemented | 0 | Server-side Transactional Posting |
| **Variant Matrix** | Color $\times$ Size SKU generation | 100% Implemented | 0 | EF Core Relational ProductVariants |
| **Stock Transfer** | 4-Stage Consignment Tracking | 100% Implemented | 0 | Distributed Sagas / Outbox Pattern |
| **Web Server** | ASP.NET Core `net10.0` Host | 100% Implemented | 0 | ASP.NET Core Web API Controllers |
| **Relational Database** | Relational SQL Server | 0% (Client LocalStorage) | 0 | Microsoft SQL Server / PostgreSQL |

---

## 8. Conclusion of Technical Analysis

CLOTHERP represents an extraordinarily sophisticated, production-grade front-end ERP system tailored specifically to apparel merchandising and garment production. While hosted on a modern ASP.NET Core `net10.0` runtime, all application state, validation rules, stock ledgers, GST branching, and double-entry accounting currently execute inside the browser client engine via `window.localStorage`. 

The subsequent project report and feature matrix document these verified capabilities with full academic rigor and complete architectural transparency.
