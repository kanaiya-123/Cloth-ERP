# CLOTHERP Source Code & Architecture Technical Audit

**Auditor:** Senior Software Documentation Engineer & Code Auditor  
**Audit Target:** `D:\Cloth-ERP`  
**Date of Audit:** October 17, 2026  
**Target Submission:** BCA Final Year Project Report  

---

## 1. Executive Codebase Summary

A thorough, file-by-file forensic inspection of the Cloth ERP workspace (`D:\Cloth-ERP`) was conducted. The codebase represents a specialized, feature-dense Enterprise Resource Planning (ERP) platform designed specifically for the apparel and garment distribution industry.

### Actual Technology Stack (Verified in Code)

- **Hosting & Web Server Runtime:** ASP.NET Core (`net10.0`), configured via `Program.cs` and `ClothERP.csproj`.
- **Server Architecture:** Minimal static file host. `Program.cs` sets `WebRootPath = "."` and invokes `app.UseDefaultFiles()` with `index.html` as the default document, followed by `app.UseStaticFiles()`. **There are NO ASP.NET Core MVC controllers, NO Razor views (`.cshtml`), NO Web API controller classes, and NO server-side middleware pipelines.**
- **Front-End Architecture:** Semantic HTML5 templates (106 HTML files in root), Vanilla CSS3 (`assets/css/style.css`), Font Awesome 6.x icons, and Google Fonts (`Inter`, `Outfit`).
- **Client-Side Application Core:** Modern ES6+ Modular JavaScript organized into a clean **Service & Store Layer pattern** (`assets/js/services/`, `assets/js/components/`, `assets/js/utils/`, `assets/js/config/`).
- **Data Persistence:** Client-side browser `window.localStorage` (with fallback to `sessionStorage`). All database operations (CRUD, filtering, aggregation, ledger reconciliation, and FIFO inventory deductions) are executed in the client browser's JavaScript V8/SpiderMonkey runtime.
- **Third-Party Libraries:** Chart.js (CDN) for business intelligence and financial reporting dashboards.

> [!IMPORTANT]
> **Strict Fact-Check Verification:**
> The codebase contains **NO** Microsoft SQL Server, MySQL, SQLite, or PostgreSQL database engines. It contains **NO** Entity Framework Core DbContext classes, LINQ queries, or database migrations. It contains **NO** server-side JWT or cookie-based ASP.NET Core Identity authentication.
> Claims in any documentation implying an active SQL backend or server REST APIs represent **proposed future architecture**, NOT the current implementation.

---

## 2. Source Code Hierarchy & File Inventory

The workspace contains **106 HTML pages**, **62 JavaScript services/components**, and associated assets structured as follows:

```
D:\Cloth-ERP\
├── ClothERP.csproj              # ASP.NET Core Web SDK project file targeting net10.0
├── Program.cs                   # 17-line static file hosting entrypoint
├── index.html                   # 14-section commercial landing page
├── login.html                   # Authentication interface with 1-click role switcher
├── forgot-password.html         # Client-side password recovery flow
├── reset-password.html          # Password reset interface
├── access-denied.html           # HTTP 403 Forbidden client-side redirect page
├── dashboard.html               # Master executive dashboard & analytics hub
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
└── assets/
    ├── css/style.css            # Custom CSS styling tokens & components
    └── js/                      # 62 ES6 modules (Stores, Services, Components, Utils)
```

---

## 3. Detailed Architectural Inspection of Client-Side Services

The project uses an elegant **Store / Service separation pattern** implemented in pure modern JavaScript:

### 3.1 Store Layer (Data Access & Persistence)
Each domain module has a dedicated `*Store.js` file responsible for reading from and writing to `localStorage`. Stores provide safe default collections, handle JSON serialization/deserialization, and assign deterministic UUID/sequential prefixes (e.g., `ORD-2026-00001`, `BOM-2026-00001`, `WH-001`).

| Storage Key | Store File | Purpose / Stored Entities |
|---|---|---|
| `clotherp_products` | `productStore.js` | Product catalog, styles, categories, brands, variants ($Color \times Size$) |
| `clotherp_inventory` | `inventoryStore.js` | Variant-level stock balances ($SKU \times Warehouse$) |
| `clotherp_stock_movements` | `inventoryStore.js` | Immutable ledger of all IN, OUT, TRANSFER, ADJUST transactions |
| `clotherp_purchases` | `purchaseStore.js` | Purchase Orders, items, GST, shipment status, payments |
| `clotherp_sales` | `salesStore.js` | Sales Orders, GST tax invoices, customer tracking checkpoints |
| `clotherp_customers` | `customerStore.js` | Customer CRM profiles, credit limits, delivery addresses |
| `clotherp_suppliers` | `supplierStore.js` | Supplier records, bank details, payment terms |
| `clotherp_returns` | `returnStore.js` | Sales returns, inspection grades, credit notes issued |
| `clotherp_exchanges` | `exchangeStore.js` | Product exchanges and price adjustment vouchers |
| `clotherp_branches` | `branchStore.js` | Branch locations, GSTIN registrations |
| `clotherp_warehouses` | `warehouseStore.js` | Storage depots (Distribution, Finished Goods, Quarantine) |
| `clotherp_transfers` | `transferStore.js` | In-transit stock transfer consignments |
| `clotherp_boms` | `bomStore.js` | Garment recipes, raw material consumption, cutting wastage % |
| `clotherp_production` | `productionStore.js` | Production batches, MRP calculations, work-in-progress stages |
| `clotherp_job_work` | `jobWorkStore.js` | Outsource job orders, material custody, piece-rate payments |
| `clotherp_accounts` | `accountingStore.js` | Chart of Accounts (Assets, Liabilities, Equity, Revenue, Expense) |
| `clotherp_journal_entries` | `accountingStore.js` | Double-entry journal vouchers with balanced Debit/Credit lines |
| `clotherp_leads` | `crmStore.js` | Sales leads, Kanban pipeline deal stages, follow-ups |
| `clotherp_tenants` | `saasStore.js` | Multi-tenant tenant accounts, active plan quotas |

### 3.2 Service Layer (Business Logic & Calculations)
All domain rules are encapsulated in `*Service.js` files:
- **`taxService.js`:** Calculates Indian Goods and Services Tax (GST). Automatically detects intra-state transactions (charging **CGST + SGST** at split rates) vs. inter-state transactions (charging **IGST** at combined rates) based on company state vs. customer/supplier state.
- **`salesInventoryIntegrationService.js`:** Automatically deducts variant stock from `inventoryStore` when a sale is confirmed, recording an audit entry in `stockMovementService`.
- **`purchaseReceivingService.js`:** Processes Goods Received Notes (GRN). Validates delivered quantities against original PO limits and auto-credits physical stock into the destination warehouse.
- **`stockTransferService.js`:** Manages multi-stage stock consignments (`Draft` $\rightarrow$ `Dispatched` [Stock OUT] $\rightarrow$ `In-Transit` $\rightarrow$ `Partially Received` / `Received` [Stock IN]).
- **`productionService.js`:** Computes Material Requirements Planning (MRP) from BOM recipes, issues raw materials to WIP, and intakes verified Finished Goods.
- **`accountingService.js`:** Enforces the fundamental accounting equation $\sum \text{Debit} = \sum \text{Credit}$. Automatically generates ledger postings from sales invoices and supplier payments, and generates live Trial Balance, P&L, and Balance Sheet reports.

---

## 4. Authentication, Roles, & Permissions Audit

Authentication is handled on the client side via `assets/js/services/authService.js` and `assets/js/config/permissions.js`:

### 4.1 Demo Credentials Registry
Pre-configured demo users are registered with clear operational scopes:

| Role Name | Username | Password | Operational Access Scope |
|---|---|---|---|
| **Administrator** | `admin` (`admin@clotherp.local`) | `Admin@123` | Unrestricted full access to all ERP modules, masters, accounting, SaaS settings. |
| **Store Manager** | `manager` (`manager@clotherp.local`) | `Manager@123` | Inventory, stock adjustments, purchase approval, sales oversight, branch transfers. |
| **Sales Staff** | `sales` (`sales@clotherp.local`) | `Sales@123` | Customer CRM, sales order creation, tax invoice printing, returns intake. |
| **Purchase Staff** | `purchase` (`purchase@clotherp.local`) | `Purchase@123` | Supplier directory, PO creation, goods receiving (GRN), purchase returns. |

### 4.2 Security & Access Guard Realities
- **`authGuard.js`:** Inspects `localStorage.getItem('clotherp_auth_session')`. If the session key is missing, it captures the current URL and redirects the browser to `login.html?redirect=...`.
- **RBAC Enforcement:** Page navigation bars (`sidebar.js`, `topbar.js`) dynamically filter visible menu items according to the logged-in user's role and permission flags.
- **Client-Side Limitation:** Because security enforcement is client-side, tech-savvy users could inspect or manipulate JavaScript variables or storage in DevTools. In a production enterprise system, authorization must be validated server-side on every request via ASP.NET Core middleware and JWT tokens.

---

## 5. Technical Limitations & Future Migration Architecture

| Component | Current Implementation | Production Target (Proposed Future Roadmap) |
|---|---|---|
| **Data Storage** | Browser `window.localStorage` (5–10 MB domain quota; device-isolated). | Microsoft SQL Server / PostgreSQL managed via Entity Framework Core 10. |
| **Web Server** | ASP.NET Core serving static HTML/JS/CSS files from root. | ASP.NET Core Web API with RESTful Controller endpoints (`/api/products`, `/api/sales`). |
| **Authentication** | Client-side session storage with role-based UI gating. | ASP.NET Core Identity with PBKDF2 password hashing, JWT bearer tokens, and refresh tokens. |
| **Multi-Tenancy** | Simulated in `saasStore.js` with tenant-filtered JSON collections. | Schema-per-tenant or Column-level TenantId filtering via EF Core Global Query Filters. |
| **Reporting / Export**| Client-side CSV generator and window.print() CSS styles. | Server-side PDF generation engine (e.g., WeasyPrint, QuestPDF) and closed-XML Excel reporting. |

---

## 6. Audit Conclusion

The Cloth ERP project represents an exceptionally ambitious, highly functional, and thoughtfully engineered front-end ERP system. Its modular service architecture, variant matrix mechanics, automated stock audit trails, GST engine, and double-entry bookkeeping logic demonstrate advanced software design capabilities well suited for a BCA Honours capstone project. 

The project report will document these exact capabilities with complete academic rigor and total transparency regarding its client-side architecture.
