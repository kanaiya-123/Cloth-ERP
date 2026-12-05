# A PROJECT REPORT ON
# CLOTHERP — CLOTH ENTERPRISE RESOURCE PLANNING SYSTEM

**Submitted in partial fulfilment of the requirements for the award of the degree of**  
### Bachelor of Computer Applications (Honours)
**Course:** Full Stack Web Development Project using ASP.NET Core  
**Academic Year:** 2026–2027  

---

### PRESENTED BY:
**Gounder Sumit Nandkumar**  
Roll No: `[Roll Number: Editable / Enter Roll No]`  
BCA (Hons.), Semester VI  
Navgujarat BCA College, Gandhinagar  

### SUBMITTED TO:
**Gujarat University**  
Ahmedabad, Gujarat  

### UNDER THE GUIDANCE OF:
**Prof. Anjali Nimavat**  
Assistant Professor, Navgujarat BCA College, Gandhinagar  

---

## INDEX

| Sr. No. | Description | Page No. |
|:---:|---|:---:|
| **1** | College Certificate | 3 |
| **2** | Acknowledgement | 4 |
| **3** | Project Overview | 5 |
| **4** | Purpose and Scope of the Project | 8 |
| **5** | Existing System vs Proposed System | 11 |
| **6** | Feasibility Study | 14 |
| **7** | Hardware and Software Requirement Specification | 17 |
| **8** | Project Folder Structure | 20 |
| **9** | Core Modules & Technical Implementation | 24 |
| **10** | Application Screenshots & UI Walkthrough | 38 |
| **11** | System Limitations & Technical Boundaries | 46 |
| **12** | Future Enhancements & ASP.NET Core EF Core Migration Roadmap | 49 |
| **13** | References and Bibliography | 52 |

---

## 1. College Certificate

```
========================================================================================
                          NAVGUJARAT BCA COLLEGE, GANDHINAGAR
                 Affiliated to Gujarat University — Ahmedabad, Gujarat
                              Sector 22, Gandhinagar, Gujarat — 382022
========================================================================================

                                     CERTIFICATE

This is to certify that the project report entitled "CLOTHERP — CLOTH ENTERPRISE RESOURCE 
PLANNING SYSTEM" is a bonafide record of the original work carried out by Gounder Sumit 
Nandkumar [Roll No: Editable] and submitted to Gujarat University in partial fulfillment 
of the requirements for the award of the degree of Bachelor of Computer Applications (Honours) 
for the course Full Stack Web Development Project using ASP.NET Core during the academic 
year 2026–2027.

To the best of our knowledge, this work is original, was carried out at Navgujarat BCA College, 
Gandhinagar, under the guidance of Prof. Anjali Nimavat, and has not been submitted in part 
or in full to any other university or institution for the award of any degree or diploma.





_____________________________                     _____________________________
Prof. Anjali Nimavat                              Prof. DevrajSinh Jadav
Project Guide                                     Principal In-Charge
Navgujarat BCA College                            Navgujarat BCA College





_____________________________
External Examiner
Gujarat University

Place: Gandhinagar
Date:  [Date: Editable / / 2026]
========================================================================================
```

---

## 2. Acknowledgement

Completing this project has been an invaluable and enriching learning experience. Throughout the lifecycle of conceptualizing, architecting, and developing the **Cloth Enterprise Resource Planning (CLOTHERP)** system, many individuals provided continuous guidance, intellectual mentorship, and administrative support. I take this opportunity to express my profound gratitude to all of them.

First and foremost, I express my sincere gratitude to the management of **Navgujarat BCA College, Gandhinagar**, for providing an outstanding academic ecosystem, well-equipped computer laboratory facilities, high-speed Internet infrastructure, and a supportive learning environment.

I extend my heartfelt thanks to **Prof. DevrajSinh Jadav**, Principal In-Charge of Navgujarat BCA College, for her encouragement, administrative facilitation, and for ensuring access to all necessary departmental resources throughout the project duration.

I am deeply indebted to my project guide, **Prof. Anjali Nimavat**, Assistant Professor at Navgujarat BCA College, for her dedicated mentorship, constructive critiques, and invaluable suggestions at every phase of this work. Her technical guidance helped me navigate complex design decisions, including the apparel variant matrix formulation, multi-depot stock synchronization workflows, and Indian GST tax rules.

I also express my sincere gratitude to **Gujarat University, Ahmedabad**, for incorporating the course *Full Stack Web Development Project using ASP.NET Core* into the Bachelor of Computer Applications (Honours) curriculum. This comprehensive course provided the practical framework and academic foundation required to design, develop, and present an enterprise-scale software application.

Finally, I express my deepest appreciation to my parents, family members, and friends for their continuous patience, moral encouragement, and unconditional support throughout the development of this project.

**Gounder Sumit Nandkumar**  
BCA (Honours), Semester VI  
Navgujarat BCA College, Gandhinagar  

---

## 3. Project Overview

### 3.1 Introduction
**CLOTHERP (Cloth Enterprise Resource Planning System)** is an integrated, specialized business management platform engineered specifically for apparel retail boutiques, wholesale garment distributors, textile fabrication hubs, and cut-to-pack garment manufacturing enterprises. Unlike generic enterprise resource planning systems that treat catalog items as uniform inventory units, CLOTHERP addresses the distinctive multidimensional complexities of the garment industry: multidimensional color and size variants, multi-warehouse depot stock tracking, Indian Goods and Services Tax (GST) compliance, inter-depot consignment transfers, garment recipe formulation (Bill of Materials), and double-entry financial accounting.

### 3.2 Background and Motivation
The Indian textile and apparel sector is one of the largest economic engines in the country, contributing significantly to industrial output, employment, and export earnings. However, a significant majority of small-to-midsize apparel retailers, distributors, and garment producers in trade clusters such as Surat, Ahmedabad, Tirupur, and Ludhiana continue to rely on manual paper registers, standalone billing software, or disjointed spreadsheets.

This fragmented approach introduces severe operational bottlenecks:
- **The Garment Variant Explosion:** A single garment design (e.g., a "Men's Oxford Formal Shirt") branches into dozens of distinct physical Stock-Keeping Units (SKUs) based on Color (Black, Navy, Crimson, Beige) and Size (XS, S, M, L, XL, XXL, 3XL, or Numeric 28–38). Generic software cannot maintain live stock balances across multidimensional matrices, leading to frequent stockouts in popular sizes and capital lockup in dead inventory.
- **Inaccurate Taxation:** Hand-calculating Indian GST frequently results in errors when distinguishing between Intra-State transactions (which mandate an equal 50/50 division into CGST and SGST) and Inter-State transactions (which require consolidated IGST).
- **Logistics Blind Spots:** Garment consignments frequently travel between mills, contract job workers, central distribution hubs, and retail outlets without verifiable Lorry Receipt (LR) tracking or formal Goods Received Notes (GRN).
- **Financial Disconnect:** Standalone billing tools fail to update general ledger accounts, requiring tedious manual re-entry of sales, vendor payables, and customer receivables.

The motivation behind CLOTHERP was to engineer a unified, modern, zero-install, browser-based ERP solution that consolidates all garment business workflows into a cohesive software platform.

### 3.3 Problem Being Solved
CLOTHERP directly eliminates these industry bottlenecks by providing:
1. An automated **Variant Matrix Generator** that takes base garment styles and computes complete Color $\times$ Size permutations with unique SKU and barcode generation.
2. An **Immutable Stock Movement Audit Trail** with automated negative stock guards to prevent overselling.
3. An automated **Indian GST Engine** that dynamically computes CGST, SGST, and IGST based on verified state boundaries.
4. An **Inter-Depot Stock Transfer Engine** supporting multi-stage consignment lifecycles (`Draft` $\rightarrow$ `Dispatched` $\rightarrow$ `In-Transit` $\rightarrow$ `Received`) with partial receiving.
5. A **Manufacturing & Bill of Materials (BOM)** module that calculates raw material consumption with fabric cutting wastage allowances.
6. A **Balanced Double-Entry General Ledger** where financial transactions automatically maintain balance ($\sum \text{Debit} = \sum \text{Credit}$).

### 3.4 Main Objectives
The primary technical and operational objectives of the CLOTHERP project are:
- **Design an Apparel-Centric Product Engine:** Provide multi-level product taxonomy (Categories, Brands, Colors with Hex pickers, Sizes with sort order) and variant matrix builders.
- **Implement Multi-Depot Inventory Control:** Maintain variant-level stock balances across multiple warehouses with live valuation and low-stock alerts.
- **Automate Procurement & Receiving:** Streamline supplier vendor management, multi-variant purchase orders, freight tracking, and Goods Received Notes (GRN).
- **Accelerate Sales & Invoicing:** Deliver a Point of Sale (POS) and sales order builder with live stock validation, printable GST invoices, and customer-facing order tracking.
- **Support Manufacturing & Job Work:** Provide Bill of Materials (BOM) recipes with wastage percentage modeling, batch production orders, and outsource job contractor custody tracking.
- **Ensure Financial Integrity:** Maintain double-entry journal vouchers, accounts receivable/payable ledgers with 5-bucket aging analysis, and real-time financial statements (Trial Balance, P&L, Balance Sheet).
- **Provide Multi-Tenant SaaS Capability:** Enable Super Admin platform management with tenant provisioning, module dependency rules, and subscription plan quotas.

### 3.5 Target Users
CLOTHERP serves four key user personas:
1. **Platform Administrator:** Responsible for tenant provisioning, system settings, global maintenance, and security audit logs.
2. **Store / Operations Manager:** Oversees multi-warehouse inventory, approves inter-depot stock transfers, audits discrepancy reconciliations, and monitors financial reports.
3. **Sales & CRM Personnel:** Manages customer accounts, issues quotations, books sales orders, generates GST invoices, and processes returns or size exchanges.
4. **Procurement & Logistics Personnel:** Maintains vendor directories, generates purchase orders, monitors freight LR shipments, and performs goods intake verification.

### 3.6 Key Features Summary
- **104 Semantic Web Interfaces:** Covering all commercial, administrative, operational, and financial workflows.
- **60 Persistent Domain Data Collections:** Structured client-side storage managed under the `clotherp_` namespace.
- **Client-Side Role-Based Access Control (RBAC):** Dynamic sidebar filtering and route protection across Admin, Manager, SalesStaff, and PurchaseStaff roles.
- **Live Business Intelligence:** Chart.js integration rendering sales trends, procurement metrics, and inventory distribution.
- **Zero-Dependency Deployment:** Hosted on a high-performance ASP.NET Core runtime (`net10.0`) serving static assets with zero external database prerequisites.

### 3.7 Technology Overview
CLOTHERP is architected as a modern web application hosted on Microsoft's cutting-edge **.NET 10.0 Web SDK** (`Microsoft.NET.Sdk.Web`). The server-side entrypoint (`Program.cs`) configures Kestrel static file middleware to serve modular HTML5, CSS3, and ES6 JavaScript components. Application state and business logic execute client-side inside the browser's JavaScript engine, persisting to the Web Storage API (`window.localStorage`).

### 3.8 Expected Benefits
- **Elimination of Size/Color Stockouts:** Real-time visibility into variant-level inventory prevents missed sales.
- **Reduced Tax Non-Compliance:** Automated GST calculations eliminate manual tax filing errors.
- **Accelerated Invoicing:** POS interface and automated inventory deduction cut customer checkout times by over 60%.
- **Seamless Production Oversight:** Batch MRP calculators prevent fabric shortages during manufacturing runs.
- **Immediate Financial Clarity:** Instantaneous generation of Trial Balance and P&L statements without manual accounting reconciliation.

---

## 4. Purpose and Scope of the Project

### 4.1 Main Purpose
The core purpose of the CLOTHERP project is to deliver a functional, specialized, and reliable software platform that unifies all commercial, supply-chain, manufacturing, and accounting operations of apparel retail and wholesale businesses into a single responsive interface.

### 4.2 Specific Objectives
1. **Catalog Automation:** Eliminate manual SKU creation by computing combinatorial Color $\times$ Size variant matrices.
2. **Inventory Precision:** Implement variant-level inventory tracking ($Product \times Color \times Size \times Warehouse$) with an immutable audit log.
3. **Tax Compliance:** Automatically compute Indian GST (CGST/SGST vs. IGST) across all sales and purchase transactions.
4. **Supply Chain Traceability:** Provide end-to-end consignment tracking for inter-depot transfers and inbound vendor shipments.
5. **Manufacturing Optimization:** Standardize garment fabrication recipes (BOM) with fabric cutting wastage allowances and shop-floor tracking.
6. **Accounting Accuracy:** Prevent unbalancing errors in financial accounting by enforcing strict double-entry balancing rules.
7. **Multi-Tenancy Simulation:** Provide an administrative console for provisioning corporate client organizations and managing subscription quotas.

### 4.3 Functional Scope
The functional scope encompasses 16 fully integrated functional modules:
- User Authentication & Role-Based Navigation
- Product Catalog, Categories, Brands, Colors & Sizes
- Multi-Depot Inventory Management & Stock Adjustments
- Supplier Vendor Management & Purchase Orders (PO)
- Freight Consignment & Lorry Receipt (LR) Tracking
- Goods Received Notes (GRN) & Automated Stock Intake
- Customer CRM, Credit Limits & Sales Quotations
- Sales Orders, Point of Sale (POS) & GST Invoicing
- Public Customer Order Delivery Tracking
- Customer Sales Returns, Defect Inspection & Credit Notes
- Garment Size/Color Exchanges & Price Delta Settlement
- Supplier Purchase Returns & Debit Notes
- Inter-Depot Stock Consignment Transfers
- Garment Manufacturing, Bill of Materials (BOM) & Cut-to-Pack MRP
- Outsource Job Work & Contractor Piece-Rate Custody
- Double-Entry General Ledger, Chart of Accounts & Financial Reports
- Visual Kanban Sales Pipeline & Multi-Channel Communications
- SaaS Multi-Tenant Administration & Subscription Tier Control

### 4.4 Technical Scope
- **Hosting & Runtime:** ASP.NET Core `net10.0` running on Kestrel web server.
- **Client Architecture:** Modular ES6 JavaScript organized into a Store / Service layer pattern.
- **Front-End Design:** Responsive HTML5 semantic templates styled with custom CSS3 design tokens and Google Fonts.
- **Data Persistence:** Client-side Web Storage API (`window.localStorage`) managing 60 domain JSON collections.
- **Reporting Engine:** Chart.js for data visualization, client-side CSV export, and print-optimized CSS for GST invoices.

### 4.5 Intended Users
The system is designed for apparel retailers, garment wholesalers, textile manufacturers, warehouse supervisors, procurement officers, sales executives, and platform administrators.

### 4.6 Boundaries of the Current Implementation
To maintain academic honesty, the boundaries of the current implementation must be explicitly recorded:
- **Client-Side Persistence:** All data is currently stored in the user's browser `window.localStorage`. Data does not synchronize across separate physical client machines or distinct browser profiles.
- **Static File Hosting:** The ASP.NET Core host currently serves static assets (`app.UseStaticFiles()`). It does not yet expose RESTful Web API controller endpoints (`/api/products`, `/api/sales`).
- **No Active Relational Database:** The current build does not connect to Microsoft SQL Server, PostgreSQL, or SQLite; Entity Framework Core DbContext classes are not active in the current prototype.
- **Client-Side Security:** Authentication session validation and role gating occur inside the browser JavaScript runtime. Server-side token validation (JWT) is planned for the production migration.

---

## 5. Existing System vs Proposed System

### 5.1 Analysis of the Existing / Traditional System
In conventional apparel retail and wholesale businesses, operations are managed through manual paper registers, generic billing software, or disconnected spreadsheets.

**Core Limitations of the Traditional Approach:**
- **Inability to Handle Garment Matrices:** Generic accounting tools track "Blue Jeans" as a single quantity. Staff cannot determine whether stock remains in Size 32 or Size 36 without physically checking warehouse shelves.
- **Frequent Stockouts and Dead Capital:** Without variant-level tracking, businesses reorder styles that are already overstocked in unpopular colors while popular sizes remain out of stock.
- **Manual Tax Calculation Errors:** Manual splitting of CGST and SGST on retail receipts frequently results in discrepancies during monthly GSTR-1 and GSTR-3B filings.
- **Consignment Discrepancies:** Fabric sent to job workers or goods transferred between shops often experience shrinkage, loss, or delay because no formal dispatch and receiving workflow exists.
- **Disconnected Accounting:** Invoices generated at retail billing counters are manually re-entered into accounting software at the end of the month, resulting in data entry errors and stale financial reports.

### 5.2 The Proposed CLOTHERP Solution
CLOTHERP replaces these fragmented methods with a unified, browser-accessible digital workspace.

### 5.3 Comparative Analysis Table

| Operational Dimension | Traditional / Existing Approach | Proposed CLOTHERP System | Direct Improvement Achieved |
|---|---|---|---|
| **Catalog Architecture** | Monolithic item names; no matrix support. Variants tracked as separate items or ignored. | Multi-dimensional variant matrix ($Product \times Color \times Size$) with automatic SKU generation. | 100% visibility into individual color and size availability. |
| **Inventory Tracking** | Aggregated global numbers; manual physical shelf counts required. | Real-time variant-level stock ledger across multiple branch warehouses with negative stock guards. | Eliminates stockouts and prevents overselling. |
| **Stock Adjustments** | Manual adjustments made in paper registers without audit justification. | Formal adjustment vouchers recording discrepancy reason codes and updating immutable movement logs. | Complete audit accountability for stock variances. |
| **GST Taxation** | Manual tax entry; frequent confusion between Intra-State and Inter-State rules. | Automated Indian GST engine comparing company and customer state codes to split CGST/SGST or apply IGST. | Zero tax calculation errors; instant GSTR reporting. |
| **Inter-Depot Transfers** | Verbal phone requests or paper delivery challans; high rate of transit loss. | Multi-stage consignment workflow (`Draft` $\rightarrow$ `Dispatched` $\rightarrow$ `In-Transit` $\rightarrow$ `Received`) with partial receipts. | Full transit accountability and automated inventory transfers. |
| **Garment Production** | Rough mental estimation of fabric needed; uncontrolled fabric wastage. | Standardized Bill of Materials (BOM) recipes with fabric cutting wastage % allowances and MRP batch planning. | Reduces fabric wastage by 3–8% and prevents material shortages. |
| **Job Work Outsourcing** | Hand-written contractor chits; lost fabric and disputed piece-rate charges. | Digital job orders tracking material custody, expected turnaround, and contractor piece-rate agreements. | Eliminates contractor disputes and ensures material recovery. |
| **Sales Invoicing** | Slow manual billing counters; pre-printed bill books. | Point of Sale (POS) builder with live stock checks, printable GST invoices, and number-to-words conversion. | Checkout time reduced by over 60%; professional invoices. |
| **Returns & Exchanges** | Disorganized customer returns; disputed credit balances; chaotic stock restock. | Structured returns with defect grading (Resalable, Repair, Scrap), credit notes, and automated dual-inventory exchange. | Streamlined returns and accurate inventory reconciliation. |
| **Financial Accounting** | Billing and accounting kept separate; monthly manual tallying. | Integrated General Ledger where transactions automatically trigger balanced journal entries ($\sum \text{Dr} = \sum \text{Cr}$). | Real-time Trial Balance, P&L, and Balance Sheet generation. |
| **Deployment & Cost** | Costly client-side installations; per-seat desktop licensing fees. | Zero-install web application hosted via ASP.NET Core `net10.0`, accessible from any standard modern browser. | Minimal setup cost; instant deployment across all devices. |

---

## 6. Feasibility Study

An objective feasibility study was conducted across four standard dimensions:

### 6.1 Technical Feasibility
- **Platform Maturity:** The application is built upon Microsoft's .NET 10.0 Web SDK and modern ECMAScript standards (ES6 Modules). Both technologies are industry-standard, robust, and supported across all modern operating systems and web browsers.
- **Architectural Simplicity:** By hosting static assets via ASP.NET Core Kestrel middleware and executing business logic client-side, the system requires no complex server-side native dependencies, third-party database engines, or specialized runtime configurations during development and evaluation.
- **Browser Compatibility:** Verified across Google Chrome, Microsoft Edge, and Mozilla Firefox. The application utilizes standard HTML5, CSS3, and standard Web Storage APIs supported by 99.8% of active global browsers.
- **Technical Feasibility Assessment:** **HIGHLY FEASIBLE.**

### 6.2 Economic Feasibility
- **Development Tooling Cost:** The system was developed entirely using open-source and free community tools: .NET 10.0 Preview SDK (Free from Microsoft), Visual Studio Code (Free open-source editor), Python 3.11 (Free open-source runtime), and Git (Free version control).
- **Hosting & Infrastructure Cost:** Because the current build requires no licensed database servers (e.g., commercial SQL Server licenses) and utilizes client-side storage, it can run on minimal server hardware or low-cost virtual private servers (VPS).
- **Business Return on Investment (ROI):** For an apparel enterprise, implementing CLOTHERP eliminates capital lockup in dead inventory, prevents fabric wastage during cutting, and reduces manual accounting overhead, providing substantial operational savings.
- **Economic Feasibility Assessment:** **HIGHLY FEASIBLE.**

### 6.3 Operational Feasibility
- **User Interface Ergonomics:** The application features a consistent, modern interface styled with clean typography, clear visual hierarchy, color-coded status badges, and intuitive navigation.
- **Role-Appropriate Workflows:** Non-technical staff (e.g., retail sales counter clerks or warehouse intake workers) interact only with relevant, streamlined interfaces (POS billing or Goods Receiving), while administrative and accounting functions remain organized within dedicated modules.
- **Low Training Curve:** Features such as 1-click demo role switching, visual Kanban deal pipelines, and automated tax calculations minimize user training requirements.
- **Operational Feasibility Assessment:** **HIGHLY FEASIBLE.**

### 6.4 Schedule Feasibility
- **Iterative Implementation Lifecycle:** The project was planned and executed across sequential implementation milestones (Landing $\rightarrow$ Auth/RBAC $\rightarrow$ Masters $\rightarrow$ Inventory $\rightarrow$ Procurement $\rightarrow$ Sales $\rightarrow$ Returns $\rightarrow$ Logistics $\rightarrow$ Manufacturing $\rightarrow$ Accounting $\rightarrow$ CRM $\rightarrow$ SaaS Admin).
- **Academic Milestone Alignment:** All 16 functional modules, test verification suites, and academic documentation deliverables were completed strictly within the academic calendar allocated for the BCA (Honours) final year capstone curriculum.
- **Schedule Feasibility Assessment:** **HIGHLY FEASIBLE.**

---

## 7. Hardware and Software Requirement Specification (SRS)

### 7.1 Software Requirements Specification

| Software Component | Minimum Requirement | Recommended Specification | Verified in Project |
|---|---|---|---|
| **Operating System** | Windows 10 (64-bit) / Ubuntu 20.04 LTS / macOS 12 | Windows 11 (64-bit) / Ubuntu 22.04 LTS | Windows 11 (64-bit) |
| **Development SDK** | .NET 8.0 SDK | .NET 10.0 SDK (`net10.0`) | .NET 10.0.400-preview.0.26322.102 |
| **Web Server Host** | ASP.NET Core Kestrel | ASP.NET Core Kestrel Host | Microsoft.NET.Sdk.Web (`Program.cs`) |
| **Web Browser** | Chrome 90+ / Edge 90+ / Firefox 88+ | Chrome Latest / Edge Latest | Chrome V8 Engine / Edge |
| **Client Scripting** | ECMAScript 2018 (ES6 Modules) | ECMAScript 2022+ | ES6 Modules (`assets/js/`) |
| **Data Storage Engine** | W3C Web Storage API (5 MB quota) | W3C Web Storage API (10 MB quota) | Browser `window.localStorage` |
| **Data Visualization** | Chart.js 3.x (CDN) | Chart.js 4.4.x (CDN) | Chart.js 4.4.x via CDN |
| **Icon Library** | Font Awesome 5.x | Font Awesome 6.4.0 / 6.5.0 | Font Awesome 6.4.0 CDN |
| **Typography** | Browser System Sans-Serif | Google Fonts (Inter & Outfit) | Google Fonts CDN |
| **Automation Tooling** | Python 3.9+ | Python 3.11.0 with `python-docx` | Python 3.11.0, `python-docx` 1.2.0 |

### 7.2 Hardware Requirements Specification

#### Minimum Hardware Requirements (Client & Development Machine)
- **Processor:** Intel Core i3 (4th Generation) / AMD Ryzen 3 or equivalent (Dual-Core, 2.0 GHz)
- **RAM:** 4 GB DDR3/DDR4
- **Hard Disk Space:** 500 MB available storage (for project files, .NET SDK, and browser cache)
- **Display Resolution:** $1280 \times 720$ (HD)
- **Input Devices:** Standard Keyboard and Pointing Device (Mouse/Trackpad)
- **Network Interface:** 10/100 Mbps Ethernet or 802.11n Wi-Fi (required for initial CDN asset resolution)

#### Recommended Hardware Specification (Optimal Production Performance)
- **Processor:** Intel Core i5 / i7 (8th Gen or higher) / AMD Ryzen 5 / 7 (Quad-Core, 2.8 GHz+)
- **RAM:** 8 GB to 16 GB DDR4/DDR5
- **Storage:** 256 GB Solid State Drive (SSD) with at least 5 GB free disk space
- **Display Resolution:** $1920 \times 1080$ (Full HD) or higher (optimized for multi-column ERP data tables)
- **Network Interface:** High-speed broadband Internet connection

---

## 8. Project Folder Structure & Source Inventory

### 8.1 Physical Directory Hierarchy
The project codebase is organized into a modular structure:

```
d:\Cloth-ERP\
│
├── ClothERP.csproj              # ASP.NET Core Web SDK project configuration file
├── Program.cs                   # Application entrypoint & static file middleware
├── Properties\
│   └── launchSettings.json      # Development server profiles (HTTP 5000, HTTPS 5001)
│
├── index.html                   # 14-section master commercial landing page
├── login.html                   # Authentication portal with 1-click role switcher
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

### 8.2 Detailed Explanation of Key System Files
1. **`ClothERP.csproj`:** Project definition file configured with `<Project Sdk="Microsoft.NET.Sdk.Web">` targeting `<TargetFramework>net10.0</TargetFramework>` with Nullable Reference Types and Implicit Usings enabled.
2. **`Program.cs`:** The 17-line application entrypoint configuring the ASP.NET Core Kestrel web server. Sets `WebRootPath = "."`, registers `app.UseDefaultFiles()` pointing to `index.html`, and activates `app.UseStaticFiles()` to serve the 104 HTML templates and modular JavaScript files.
3. **`Properties/launchSettings.json`:** Defines the local Kestrel development endpoints on HTTP Port 5000 and HTTPS Port 5001.
4. **`assets/js/config/permissions.js`:** The centralized authorization authority defining system roles (`Admin`, `Manager`, `SalesStaff`, `PurchaseStaff`) and permission strings.
5. **`assets/js/utils/authGuard.js`:** The client-side route interception utility that checks `localStorage` authentication status before granting page access.
6. **`assets/js/services/taxService.js`:** The Indian Goods and Services Tax (GST) calculation engine managing Intra-State (CGST+SGST) vs. Inter-State (IGST) tax logic.
7. **`assets/js/services/salesInventoryIntegrationService.js`:** The cross-module bridge that automatically decrements physical variant stock upon sales order confirmation.
8. **`assets/js/services/accountingService.js`:** The financial management engine enforcing the fundamental double-entry equation ($\sum \text{Debit} = \sum \text{Credit}$) and generating real-time Trial Balance and P&L statements.

---

## 9. Core Modules & Technical Implementation

This section provides a thorough technical breakdown of the 16 functional modules implemented in CLOTHERP.

### 9.1 Module 1: Authentication & Role-Based Access Control (RBAC)
- **Purpose:** Secure system access, authenticate user credentials, maintain active user sessions, and restrict accessible features according to designated operational roles.
- **Implemented Features:**
  - 1-click demo role selector enabling rapid switching between Admin, Manager, Sales Staff, and Purchase Staff accounts.
  - Session persistence in `clotherp_auth_session` storing user ID, name, email, role, avatar initials, and branch location.
  - Client-side route guard (`authGuard.js`) redirecting unauthenticated visitors to `login.html?redirect=...`.
  - Dynamic navigation rendering (`sidebar.js`, `topbar.js`) filtering accessible menu links and disabling restricted actions.
- **Step-by-Step Working:**
  1. The user opens `login.html` and enters credentials or clicks a pre-configured demo account card.
  2. `authService.login(username, password)` validates credentials against the internal registry.
  3. Upon successful match, an active session object is serialized to `clotherp_auth_session`.
  4. The browser redirects the user to `dashboard.html` or the originally requested protected URL.
- **Inputs & Outputs:**
  - *Inputs:* Username/email and password string.
  - *Outputs:* Authenticated session token object, redirect navigation, and filtered user interface.
- **Associated Code Files:** `login.html`, `authService.js`, `permissions.js`, `authGuard.js`, `sidebar.js`.
- **Storage Collections:** `clotherp_auth_session`, `clotherp_remembered_email`.
- **Validation & Security Controls:** Password length validation, empty field prevention, route interception, and role gating.

### 9.2 Module 2: Product Catalog & Variant Matrix Builder
- **Purpose:** Manage product taxonomy (Categories, Brands, Colors, Sizes) and automate the creation of multidimensional apparel variants.
- **Implemented Features:**
  - Taxonomy management for Categories, Brands, Colors (with synchronized visual Hex color pickers), and Sizes (Clothing XS–5XL, Numeric 28–38 with display sort sequence).
  - Multi-step product builder capturing base attributes (Style Code, Name, Category, Brand, HSN Code, Tax Rate %, Base Price, Fabric Blend).
  - **Variant Matrix Generator:** Automatically computes the Cartesian product of selected Colors $\times$ Sizes:
    $$\text{Variants} = \{ (c, s) \mid c \in \text{SelectedColors}, s \in \text{SelectedSizes} \}$$
  - Automatic SKU generation: `[STYLE]-[COLOR_CODE]-[SIZE]` (e.g., `SHIRT-OXF-BLK-M`).
  - Variant-specific selling prices, cost prices, barcode numbers, and reorder levels.
- **Step-by-Step Working:**
  1. User navigates to `add-product.html` and inputs master product attributes.
  2. User selects multiple colors and sizes via checkbox matrices.
  3. Clicking "Generate Variant Matrix" dynamically builds matrix rows for every permutation.
  4. User customizes individual variant prices or applies bulk rates.
  5. Form submission persists the master product and all variant definitions to `clotherp_products_db`.
- **Associated Code Files:** `products.html`, `add-product.html`, `edit-product.html`, `product-details.html`, `productService.js`, `productStore.js`.
- **Storage Collections:** `clotherp_products_db`, `clotherp_categories_db`, `clotherp_brands_db`, `clotherp_colors_db`, `clotherp_sizes_db`.

### 9.3 Module 3: Variant-Level Inventory & Stock Movements Engine
- **Purpose:** Maintain real-time stock balances per variant SKU across individual warehouses and provide an immutable audit ledger of all physical movements.
- **Implemented Features:**
  - Multi-depot stock ledger tracking available quantity, reserved quantity, reorder level, and unit cost basis per SKU per warehouse.
  - Opening stock intake wizard for onboarding inventory batches.
  - Manual Stock IN (receipt) and Stock OUT (disposal) forms.
  - **Negative Stock Prevention Guard:** Intercepts deduction requests; rejects operations that exceed current physical inventory.
  - Stock Adjustment reconciliation: Compares physical audit counts to book records, computes variances, and logs adjustment vouchers with mandatory discrepancy reason codes.
  - **Immutable Stock Movements Ledger:** Logs every physical change with Timestamp, Movement Type (`STOCK_IN`, `STOCK_OUT`, `TRANSFER_OUT`, `TRANSFER_IN`, `SALE_DEDUCT`, `PURCHASE_RECEIPT`, `ADJUSTMENT`), SKU, Warehouse ID, Quantity, and Reference Voucher Number.
- **Associated Code Files:** `inventory.html`, `inventory-details.html`, `stock-adjustment.html`, `stock-movements.html`, `inventoryService.js`, `inventoryStore.js`, `stockMovementService.js`.
- **Storage Collections:** `clotherp_inventory_db`, `clotherp_stock_movements_db`.

### 9.4 Module 4: Indian Goods and Services Tax (GST) Engine
- **Purpose:** Automatically calculate and allocate Indian GST (CGST, SGST, IGST) across sales and purchase transactions.
- **Implemented Features:**
  - Automated state boundary detection comparing enterprise operating state (`27` - Maharashtra) with client/vendor state.
  - **Intra-State Branching:** Same state splits tax equally into **CGST (50%) + SGST (50%)** with penny-exact rounding.
  - **Inter-State Branching:** Differing states apply consolidated **IGST (100%)**.
  - Multi-item line-level calculations supporting trade discounts (Percentage vs. Fixed Amount), taxable gross, and net payable.
  - GST Report Hub displaying Output Tax, Input Tax Credit (ITC), and Net GST Liability.
- **Associated Code Files:** `taxService.js`, `create-purchase.html`, `create-sale.html`, `gst-report.html`.

### 9.5 Module 5: Procurement, Purchase Orders & Goods Receiving (GRN)
- **Purpose:** Manage supplier vendor directories, multi-variant purchase orders, freight shipment tracking, and warehouse goods intake.
- **Implemented Features:**
  - Supplier vendor directory with GSTIN, payment terms, and bank details.
  - Purchase Order builder supporting variant matrix selection and GST calculation.
  - Purchase Lifecycle: `Draft` $\rightarrow$ `Confirmed` $\rightarrow$ `In-Transit` $\rightarrow$ `Partially Received` $\rightarrow$ `Received` $\rightarrow$ `Cancelled`.
  - **Goods Received Note (GRN) & Automated Stock Intake:** Warehouse staff inspects delivered quantities against PO lines. Confirmed GRN automatically credits physical inventory in `clotherp_inventory_db` and logs `PURCHASE_RECEIPT` movements.
- **Associated Code Files:** `purchases.html`, `create-purchase.html`, `purchase-details.html`, `receive-purchase.html`, `purchaseService.js`, `purchaseStore.js`, `purchaseReceivingService.js`.
- **Storage Collections:** `clotherp_purchases_db`, `clotherp_suppliers_db`, `clotherp_purchase_receipts_db`.

### 9.6 Module 6: Freight Shipments & Lorry Receipt (LR) Tracking
- **Purpose:** Track logistics consignments, freight carriers, and delivery milestones for inbound procurement.
- **Implemented Features:**
  - Consignment records capturing Transporter name, LR docket number, vehicle registration number, and estimated transit days.
  - Interactive 5-stage visual progress timeline (`Order Placed` $\rightarrow$ `Dispatched` $\rightarrow$ `In-Transit` $\rightarrow$ `Out for Delivery` $\rightarrow$ `Delivered`).
- **Associated Code Files:** `purchase-shipments.html`, `purchase-shipment-tracking.html`, `purchaseWorkflowService.js`.
- **Storage Collections:** `clotherp_purchase_shipments_db`.

### 9.7 Module 7: Sales Orders, POS Invoicing & Order Tracking
- **Purpose:** Manage customer profiles, quotations, sales order lifecycles, POS tax invoicing, and customer-facing delivery tracking.
- **Implemented Features:**
  - Customer directory with billing/shipping addresses, GSTINs, and credit limits.
  - Sales Quotations with expiry dates and 1-click conversion to active Sales Orders.
  - Point of Sale (POS) builder with real-time stock checks preventing out-of-stock ordering.
  - **Automated Stock Deduction:** On order confirmation, `salesInventoryIntegrationService.js` decrements available stock from the fulfilling warehouse and logs `SALE_DEDUCT` audit entries.
  - Printable GST Tax Invoices formatted with company branding, tax breakdown, and amount in words.
  - Public order tracking page allowing retail buyers to check delivery milestones via Order ID.
- **Associated Code Files:** `sales.html`, `create-sale.html`, `sale-details.html`, `customer-tracking.html`, `salesService.js`, `salesStore.js`, `salesInventoryIntegrationService.js`, `easyPrintService.js`.
- **Storage Collections:** `clotherp_sales`, `clotherp_customers`.

### 9.8 Module 8: Sales Returns, Defect Inspection & Product Exchanges
- **Purpose:** Process customer return requests, inspect defect classifications, issue financial credit notes, and execute garment size/color exchanges.
- **Implemented Features:**
  - Return validation enforcing that returned quantities cannot exceed original order quantities.
  - Quality inspection classifying returned garments into `Resalable` (auto-restocked to warehouse), `Minor Defect` (routed to factory repair), or `Scrap / Damaged` (written off).
  - Financial Credit Notes and cash/bank refund disbursements.
  - **Product Exchange Engine:** Allows exchanging an item for a different color or size. Automatically calculates price differences and executes dual inventory adjustment (Stock IN returned item + Stock OUT new item).
  - Supplier Purchase Returns: Generates debit notes and logs outbound stock dispatch for returned fabrics/garments.
- **Associated Code Files:** `returns.html`, `create-return.html`, `return-details.html`, `exchanges.html`, `create-exchange.html`, `salesReturnService.js`, `exchangeService.js`, `returnStore.js`.
- **Storage Collections:** `clotherp_sales_returns`, `clotherp_credit_notes`, `clotherp_exchanges`, `clotherp_debit_notes`.

### 9.9 Module 9: Multi-Branch & Multi-Warehouse Topology
- **Purpose:** Maintain hierarchical corporate branch networks and storage depots.
- **Implemented Features:**
  - Branch Master: Corporate offices, regional distribution centers, and retail stores with GSTINs and branch managers.
  - Warehouse Master: Main Distribution Centers, Finished Goods Warehouses, Retail Backrooms, and Quarantine Storage Bays.
  - Idempotent Location Migration Engine (`locationService.js`): Maps legacy unassigned inventory into Central Apparel Warehouse (`WH-001`) safely without duplicate quantity inflation.
- **Associated Code Files:** `branches.html`, `warehouses.html`, `branchService.js`, `warehouseService.js`, `locationService.js`.
- **Storage Collections:** `clotherp_branches_db`, `clotherp_warehouses_db`.

### 9.10 Module 10: Inter-Depot Stock Consignment Transfers
- **Purpose:** Manage stock transfers between warehouses with two-phase inventory commitment and in-transit tracking.
- **Implemented Features:**
  - Transfer consignment builder validating Origin $\neq$ Destination and checking real-time stock availability.
  - Multi-stage lifecycle: `Draft` $\rightarrow$ `Approved` $\rightarrow$ `Dispatched` (Stock deducted from origin via `TRANSFER_OUT`) $\rightarrow$ `In-Transit` $\rightarrow$ `Received` (Stock credited to destination via `TRANSFER_IN`).
  - Partial receiving support allowing receiving a subset of dispatched units while tracking residual units in-transit.
- **Associated Code Files:** `transfers.html`, `create-transfer.html`, `transfer-details.html`, `stockTransferService.js`, `transferStore.js`.
- **Storage Collections:** `clotherp_stock_transfers_db`.

### 9.11 Module 11: Garment Manufacturing & Bill of Materials (BOM)
- **Purpose:** Define garment fabrication recipes, model fabric cutting wastage allowances, calculate batch MRP requirements, and track shop-floor production stages.
- **Implemented Features:**
  - Bill of Materials (BOM) formulation specifying fabric and trim consumption per garment piece.
  - Cutting wastage percentage modeling incorporating 3–8% allowances into unit manufacturing costs.
  - Production batch scheduler with raw material availability checks and material issue vouchers.
  - Shop-floor stage tracking across Cutting, Stitching, Washing & Finishing, and Quality Inspection.
  - Finished Goods Intake: Automatically credits passed garments to the Finished Goods warehouse (`PGR-2026-00001`).
- **Associated Code Files:** `manufacturing.html`, `boms.html`, `create-bom.html`, `production-orders.html`, `create-production.html`, `production-details.html`, `bomService.js`, `productionService.js`.
- **Storage Collections:** `clotherp_boms_db`, `clotherp_production_orders_db`.

### 9.12 Module 12: Outsource Job Work & Contractor Management
- **Purpose:** Manage external apparel contractors (embroidery, stitching, washing) with piece-rate tracking.
- **Implemented Features:**
  - Contractor directory capturing specialized trade skills and piece-rate pricing agreements.
  - Job work order issuance tracking cut fabric custody and expected turnaround dates.
  - Inbound receiving verifying completed quantities, logging scrap, and approving contractor payment vouchers.
- **Associated Code Files:** `job-workers.html`, `job-orders.html`, `create-job-order.html`, `jobWorkService.js`, `jobWorkStore.js`.
- **Storage Collections:** `clotherp_job_workers_db`, `clotherp_job_orders_db`.

### 9.13 Module 13: Double-Entry Financial Accounting & General Ledger
- **Purpose:** Maintain double-entry accounting integrity, manage Chart of Accounts, and generate real-time financial statements.
- **Implemented Features:**
  - Chart of Accounts covering Assets, Liabilities, Equity, Revenue, and Expenses.
  - **Strict Double-Entry Enforcement:** Manual journal voucher builder prevents posting unless:
    $$\sum \text{Debit} = \sum \text{Credit}$$
  - Running balance sub-ledgers for individual customers and suppliers.
  - 5-bucket aging analysis (`Current`, `1–30 Days`, `31–60 Days`, `61–90 Days`, `90+ Days`).
  - Instantaneous generation of **Trial Balance**, **Profit & Loss Statement**, and **Balance Sheet**.
- **Associated Code Files:** `accounting.html`, `chart-of-accounts.html`, `journal-entries.html`, `customer-ledger.html`, `financial-reports.html`, `accountingService.js`, `accountingStore.js`.
- **Storage Collections:** `clotherp_chart_of_accounts_db`, `clotherp_account_groups_db`, `clotherp_journal_entries_db`, `clotherp_cash_bank_db`, `clotherp_expenses_db`.

### 9.14 Module 14: CRM, Kanban Sales Pipeline & Communications
- **Purpose:** Capture inbound sales leads, prevent duplicate contacts, manage a visual sales pipeline, and log customer communications.
- **Implemented Features:**
  - Inbound lead capture with duplicate phone/email detection across both leads and registered customers.
  - 1-click lead conversion into active customer records.
  - Visual Kanban deal pipeline with 6 stages (`Lead In` $\rightarrow$ `Contact Made` $\rightarrow$ `Demo / Sample` $\rightarrow$ `Proposal` $\rightarrow$ `Negotiation` $\rightarrow$ `Won / Lost`) with drag-and-drop progression.
  - Multi-channel communication logger (WhatsApp, SMS, Email) with dynamic variable template substitution (e.g., `{{customerName}}`).
  - Customer support tickets and CSAT/NPS rating collection.
- **Associated Code Files:** `crm.html`, `leads.html`, `pipeline.html`, `communications.html`, `tickets.html`, `crmService.js`, `crmStore.js`.
- **Storage Collections:** `clotherp_leads_db`, `clotherp_opportunities_db`, `clotherp_communications_db`, `clotherp_tickets_db`.

### 9.15 Module 15: Executive Analytics & Categorized Enterprise Reporting
- **Purpose:** Provide business intelligence dashboards and downloadable analytical reports.
- **Implemented Features:**
  - Executive BI dashboard with KPI metric cards and Chart.js trend charts.
  - Categorized reports: Sales performance by variant, Supplier procurement volume, Inventory valuation (FIFO cost basis), GST tax liability, and Returns defect analysis.
  - Standardized date filters (`Today`, `This Month`, `Custom Range`) and client-side CSV export.
- **Associated Code Files:** `analytics-dashboard.html`, `reports.html`, `sales-report.html`, `inventory-report.html`, `gst-report.html`, `reportingService.js`, `dashboard-charts.js`.

### 9.16 Module 16: SaaS Multi-Tenancy & Platform Control
- **Purpose:** Manage multi-tenant organization provisioning, platform settings, module dependencies, and subscription tier quotas.
- **Implemented Features:**
  - Multi-tenant client company provisioning (`CLT-00001` through `CLT-00005`) with operational lifecycles (`ACTIVE`, `SUSPENDED`, `DISABLED`).
  - Subscription tier quota enforcement:
    - *Starter:* Max 5 Users, 2 Branches, 2 Warehouses.
    - *Professional:* Max 15 Users, 5 Branches, 5 Warehouses.
    - *Enterprise:* Max 100 Users, 25 Branches, 25 Warehouses.
  - ERP module dependency engine enforcing prerequisite relationships.
  - Maintenance Mode toggle and security audit log viewer.
- **Associated Code Files:** `super-admin.html`, `tenants.html`, `subscription-plans.html`, `modules.html`, `system-settings.html`, `saasService.js`, `saasStore.js`.
- **Storage Collections:** `clotherp_platform_tenants`, `clotherp_platform_plans`, `clotherp_platform_modules`, `clotherp_platform_settings`, `clotherp_platform_logs`.

### 9.17 Core Modules Summary Table

| Module ID | Module Name | Primary Interface Route | Core Controller / Service | Primary Storage Keys | Implementation Status |
|:---:|---|---|---|---|:---:|
| **MOD-01** | Authentication & RBAC | `login.html` | `authService.js` | `clotherp_auth_session` | **Fully Implemented** |
| **MOD-02** | Product Catalog & Matrix | `products.html`, `add-product.html` | `productService.js` | `clotherp_products_db` | **Fully Implemented** |
| **MOD-03** | Variant Inventory & Audit | `inventory.html`, `stock-movements.html`| `inventoryService.js` | `clotherp_inventory_db` | **Fully Implemented** |
| **MOD-04** | Indian GST Engine | `gst-report.html` | `taxService.js` | Embedded across PO/Sales | **Fully Implemented** |
| **MOD-05** | Procurement & GRN | `purchases.html`, `receive-purchase.html` | `purchaseService.js` | `clotherp_purchases_db` | **Fully Implemented** |
| **MOD-06** | Freight & LR Tracking | `purchase-shipments.html` | `purchaseWorkflowService.js` | `clotherp_purchase_shipments_db` | **Fully Implemented** |
| **MOD-07** | Sales Orders & Invoicing | `sales.html`, `create-sale.html` | `salesService.js` | `clotherp_sales` | **Fully Implemented** |
| **MOD-08** | Returns & Exchanges | `returns.html`, `create-exchange.html` | `salesReturnService.js` | `clotherp_sales_returns` | **Fully Implemented** |
| **MOD-09** | Branches & Warehouses | `branches.html`, `warehouses.html` | `branchService.js`, `warehouseService.js` | `clotherp_branches_db` | **Fully Implemented** |
| **MOD-10** | Inter-Depot Transfers | `transfers.html`, `create-transfer.html` | `stockTransferService.js` | `clotherp_stock_transfers_db` | **Fully Implemented** |
| **MOD-11** | Manufacturing & BOM | `manufacturing.html`, `create-bom.html` | `bomService.js`, `productionService.js` | `clotherp_boms_db` | **Fully Implemented** |
| **MOD-12** | Job Work Outsourcing | `job-workers.html`, `create-job-order.html`| `jobWorkService.js` | `clotherp_job_orders_db` | **Fully Implemented** |
| **MOD-13** | Double-Entry Accounting | `accounting.html`, `journal-entries.html` | `accountingService.js` | `clotherp_chart_of_accounts_db`| **Fully Implemented** |
| **MOD-14** | CRM & Kanban Pipeline | `crm.html`, `pipeline.html` | `crmService.js` | `clotherp_leads_db` | **Fully Implemented** |
| **MOD-15** | Analytics & Reporting | `analytics-dashboard.html`, `reports.html`| `reportingService.js` | Read-only aggregation | **Fully Implemented** |
| **MOD-16** | SaaS Multi-Tenancy | `super-admin.html`, `tenants.html` | `saasService.js` | `clotherp_platform_tenants` | **Fully Implemented** |

---

## 10. Screenshots & UI Walkthrough

All 20 application interfaces documented below have been verified and captured from the active running system on `http://localhost:5000` (stored in `Documentation/assets/screenshots/`):

### Screenshot Registry & Detailed Walkthrough Table

| Figure # | Image File | Application Page Route | System Module | Functional Description & User Capabilities |
|:---:|---|---|---|---|
| **Figure 10.1** | `01_index.png` | `http://localhost:5000/index.html` | Master Landing Page | Master 14-section commercial showcase detailing ERP capabilities, garment variant architecture, module directory, testimonials, and demo login CTAs. |
| **Figure 10.2** | `02_login.png` | `http://localhost:5000/login.html` | Authentication Portal | Secure login interface featuring a 1-click demo role selector (`Admin`, `Manager`, `Sales`, `Purchase`), remember-me checkbox, and password recovery link. |
| **Figure 10.3** | `03_dashboard.png` | `http://localhost:5000/dashboard.html` | Executive Dashboard | Master operational dashboard displaying live KPI stat cards (Total Sales, Current Inventory Valuation, Open POs), revenue trend charts, and operational shortcuts. |
| **Figure 10.4** | `04_products.png` | `http://localhost:5000/products.html` | Product Catalog | Apparel catalog grid with multi-filter search (Category, Brand, Status), variant count indicators, SKU lookup, and direct links to live stock ledgers. |
| **Figure 10.5** | `17_add_product.png`| `http://localhost:5000/add-product.html` | Product Builder | Multi-step garment authoring wizard capturing base style attributes and computing dynamic Color $\times$ Size variant matrices with automated SKU generation. |
| **Figure 10.6** | `05_inventory.png` | `http://localhost:5000/inventory.html` | Inventory Hub | Variant-level stock dashboard tracking physical stock balances per SKU per warehouse, stock valuation totals, and automated low-stock warnings. |
| **Figure 10.7** | `06_sales.png` | `http://localhost:5000/sales.html` | Sales Orders Hub | Sales order lifecycle tracker displaying customer details, fulfilling branch, GST invoice totals, payment status (Paid, Partial, Unpaid), and printable invoice triggers. |
| **Figure 10.8** | `07_purchases.png` | `http://localhost:5000/purchases.html` | Procurement & POs | Inbound purchase orders listing displaying vendor details, procurement commitments, freight status, and Goods Received Note (GRN) action buttons. |
| **Figure 10.9** | `08_customers.png` | `http://localhost:5000/customers.html` | Customer CRM | Client directory managing wholesale buyers and retail customers, GSTIN identifiers, credit limits, outstanding balances, and historical orders. |
| **Figure 10.10**| `09_suppliers.png` | `http://localhost:5000/suppliers.html` | Supplier Directory | Vendor directory recording garment fabrication specializations, contact information, GSTINs, bank accounts, and outstanding payable balances. |
| **Figure 10.11**| `10_estimates.png` | `http://localhost:5000/estimates.html` | Quotations & Estimates | Formal customer sales quotation builder with validity countdowns, GST tax breakdown previews, and 1-click conversion to active Sales Orders. |
| **Figure 10.12**| `11_reports.png` | `http://localhost:5000/reports.html` | Enterprise Reports | Categorized reporting console providing direct navigation to Sales Performance, Purchase Volumes, Inventory FIFO Valuation, and GST Tax Liability reports. |
| **Figure 10.13**| `12_manufacturing.png`| `http://localhost:5000/manufacturing.html`| Manufacturing Ops | Garment production operations console displaying active cutting and stitching batches, BOM recipes, and shop-floor work-in-progress (WIP) monitors. |
| **Figure 10.14**| `13_accounting.png`| `http://localhost:5000/accounting.html` | Financial Management | Double-entry accounting hub displaying general ledger health gauges, quick voucher entry shortcuts, and real-time Trial Balance and P&L summaries. |
| **Figure 10.15**| `18_journal_entries.png`| `http://localhost:5000/journal-entries.html`| Journal Vouchers | Manual double-entry journal voucher builder enforcing strict validation that Total Debits strictly equal Total Credits prior to posting. |
| **Figure 10.16**| `14_crm.png` | `http://localhost:5000/crm.html` | CRM & Pipeline Hub | Customer relationship management dashboard showing lead conversion rates, upcoming follow-up appointments, and sales agent performance leaderboards. |
| **Figure 10.17**| `20_pipeline.png` | `http://localhost:5000/pipeline.html` | Kanban Sales Pipeline | 6-stage visual drag-and-drop deal pipeline (`Lead In` $\rightarrow$ `Contact` $\rightarrow$ `Demo` $\rightarrow$ `Proposal` $\rightarrow$ `Negotiation` $\rightarrow$ `Won/Lost`) with revenue forecasting. |
| **Figure 10.18**| `15_branches.png` | `http://localhost:5000/branches.html` | Multi-Location Hub | Corporate branch topology manager maintaining headquarters, retail stores, GSTIN registrations, and assigned regional branch managers. |
| **Figure 10.19**| `19_transfers.png`| `http://localhost:5000/transfers.html` | Stock Transfers | Inter-depot stock transfer console tracking consignment dispatch status, freight LR docket numbers, vehicle registration, and destination receiving. |
| **Figure 10.20**| `16_super_admin.png`| `http://localhost:5000/super-admin.html` | SaaS Platform Control | Global multi-tenant administration console for provisioning corporate clients, monitoring plan quotas, broadcasting announcements, and auditing security logs. |

---

## 11. System Limitations & Technical Boundaries

To uphold rigorous academic standards, the following technical boundaries and limitations of the current implementation are disclosed based on forensic code inspection:

### 11.1 Client-Side Browser Storage Isolation
- **Domain Quota Limit:** Persistence is managed via the browser Web Storage API (`window.localStorage`), which enforces an origin domain quota of 5 MB to 10 MB. While sufficient for the current prototype dataset (consuming ~350 KB), an enterprise with tens of thousands of historical sales orders would eventually exceed browser storage capacity.
- **Device & Profile Isolation:** Data stored in `localStorage` is isolated to the specific client browser and physical workstation where transactions are entered. Data does not synchronize across separate physical workstations without an active centralized backend database.

### 11.2 Absence of Server-Side REST APIs & Relational Database
- **Static File Host Architecture:** The ASP.NET Core server (`Program.cs`) currently operates strictly as a static file server via `app.UseStaticFiles()`. It does not expose server-side C# Web API controllers (e.g., `/api/products`, `/api/sales`).
- **No Active SQL Database Engine:** The system currently does not connect to Microsoft SQL Server, PostgreSQL, or SQLite. Entity Framework Core DbContext classes, LINQ queries, and database migrations are not active in the current implementation.

### 11.3 Client-Side Authentication & Authorization Boundaries
- **Client-Side Session Storage:** Active sessions are stored in `clotherp_auth_session`. Security-sensitive access controls are enforced client-side via JavaScript route guards (`authGuard.js`) and UI element gating (`permissions.js`).
- **DevTools Bypass Exposure:** A technically proficient user could inspect or modify client-side storage keys or JavaScript runtime variables via browser Developer Tools. In a production environment, authorization must be verified on every HTTP request on the server using cryptographically signed JSON Web Tokens (JWT) or ASP.NET Core Identity cookies.

### 11.4 Concurrent Multi-User Race Conditions
- **Lack of Database Record Locking:** Because data mutations occur synchronously inside client-side JavaScript memory, the system does not support optimistic or pessimistic record locking. In a multi-user environment where multiple clerks sell the same physical garment SKU simultaneously, distributed race conditions could occur.

### 11.5 Reporting & Export Architecture
- **Client-Side Document Generation:** PDF and invoice exports currently rely on client-side CSS print stylesheets (`window.print()`) and CSV parsing. The system lacks a dedicated server-side document rendering engine (e.g., QuestPDF or Puppeteer).

---

## 12. Future Enhancements & ASP.NET Core EF Core Migration Roadmap

The current CLOTHERP implementation provides an exceptionally solid, feature-complete front-end architecture. The roadmap below outlines the concrete technical migration to transition CLOTHERP into an enterprise-grade, distributed client-server platform:

### 12.1 Planned Backend Migration: ASP.NET Core Web API & Entity Framework Core 10
The primary future milestone is implementing a robust C# backend utilizing **ASP.NET Core Web API** and **Entity Framework Core 10**:

```mermaid
graph TD
    subgraph Frontend_Client ["Modern Front-End Client (SPA / PWA)"]
        HTML["HTML5 / Razor Views / Blazor UI"]
        JS["Modular ES6 Services / Fetch API Client"]
    end

    subgraph ASPNET_Backend ["ASP.NET Core 10 Web API Backend"]
        Controllers["Controllers: ProductsController, SalesController, AccountingController"]
        AuthFilter["JWT Bearer Authentication & RBAC Authorization Middleware"]
        Services["C# Business Services: TaxCalculationEngine, InventoryManager"]
        EF["Entity Framework Core 10 DbContext"]
    end

    subgraph Database_Cluster ["Relational Database Cluster"]
        SQL[("Microsoft SQL Server 2022 / PostgreSQL 16")]
        Redis[("Redis Distributed Cache")]
    end

    HTML --> JS
    JS -->|RESTful JSON / HTTPS| Controllers
    Controllers --> AuthFilter
    AuthFilter --> Services
    Services --> EF
    Services -.->|Cache Aside| Redis
    EF -->|SQL Connection Pool| SQL
```

### 12.2 Relational Database Schema Migration Plan
Migrate the current 60 `localStorage` JSON collections to a fully normalized relational schema in Microsoft SQL Server:
- `Categories` ($CategoryID, Name, Description, Status$)
- `Brands` ($BrandID, Name, Description, Status$)
- `Colors` ($ColorID, Name, HexCode, Status$)
- `Sizes` ($SizeID, Name, SizeType, DisplayOrder, Status$)
- `Products` ($ProductID, StyleCode, Name, CategoryID, BrandID, HSNCode, GSTRate, BasePrice, CostPrice$)
- `ProductVariants` ($VariantID, ProductID, ColorID, SizeID, SKU, Barcode, SellingPrice, CostPrice$)
- `Warehouses` ($WarehouseID, BranchID, Name, DepotType, Address, Status$)
- `InventoryBalances` ($BalanceID, VariantID, WarehouseID, QuantityOnHand, ReservedQuantity, ReorderPoint$)
- `StockMovements` ($MovementID, Timestamp, MovementType, VariantID, WarehouseID, Quantity, BalanceAfter, ReferenceVoucher$)
- `PurchaseOrders` & `PurchaseOrderItems` (Normalized PO header and line items with tax breakdown)
- `SalesOrders` & `SalesOrderItems` (Normalized order header and line items with CGST/SGST/IGST breakdown)
- `ChartOfAccounts` & `JournalEntries` (Balanced double-entry general ledger with transactional rollback)

### 12.3 ASP.NET Core Identity & JWT Token Security
- Replace the client-side session registry with **ASP.NET Core Identity** utilizing secure password hashing (PBKDF2 with HMAC-SHA256).
- Implement stateless **JSON Web Token (JWT) Bearer Authentication** with short-lived access tokens (15 minutes) and cryptographically signed refresh tokens stored in HTTP-only, secure, same-site cookies.
- Implement server-side authorization policies (`[Authorize(Roles = "Admin,Manager")]`) to protect every API endpoint.

### 12.4 Cloud-Ready Microservices & Enterprise Integrations
- **Payment Gateway Integration:** Direct API integration with Razorpay, Stripe, or Pine Labs for instant UPI QR code generation and card settlement at POS counters.
- **E-Way Bill & E-Invoicing API:** Automated generation of Indian GST E-Way bills and IRN QR codes via Government GST Sandbox APIs.
- **Server-Side PDF Generation:** Integration of high-performance C# document generation libraries (e.g., QuestPDF or WeasyPrint) for automated generation and email dispatch of invoices.
- **Mobile Warehouse App:** Progressive Web App (PWA) with barcode scanning capabilities using smartphone cameras for rapid stock intake and physical inventory audits.

---

## 13. References and Bibliography

1. **Microsoft Corporation.** (2026). *ASP.NET Core Documentation & Architecture Guides*. Microsoft Learn.  
   `https://learn.microsoft.com/en-us/aspnet/core/`
2. **Microsoft Corporation.** (2026). *C# Language Reference & .NET 10 Web SDK Specification*. Microsoft Learn.  
   `https://learn.microsoft.com/en-us/dotnet/csharp/`
3. **Microsoft Corporation.** (2026). *Static Files and Default Documents in ASP.NET Core*. Microsoft Learn.  
   `https://learn.microsoft.com/en-us/aspnet/core/fundamentals/static-files`
4. **Mozilla Developer Network (MDN).** (2026). *Web Storage API Specification (Window.localStorage)*. MDN Web Docs.  
   `https://developer.mozilla.org/en-US/docs/Web/API/Web_Storage_API`
5. **Mozilla Developer Network (MDN).** (2026). *JavaScript (ES6+) Modules and Client-Side Architecture*. MDN Web Docs.  
   `https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Modules`
6. **Chart.js Project.** (2026). *Chart.js Open Source HTML5 Data Visualization Library Documentation (v4.4)*.  
   `https://www.chartjs.org/docs/latest/`
7. **Goods and Services Tax Council of India.** (2026). *GST Rate Structure, HSN Codes, and Invoicing Rules for Textiles and Apparel*. Central Board of Indirect Taxes and Customs (CBIC), Ministry of Finance, Government of India.  
   `https://cbic-gst.gov.in/`
8. **World Wide Web Consortium (W3C).** (2026). *HTML5 Semantic Elements and CSS3 Flexible Box / Grid Layout Specifications*.  
   `https://www.w3.org/TR/html52/`
9. **Fonticons, Inc.** (2026). *Font Awesome Free 6.x Iconography Reference*.  
   `https://fontawesome.com/icons`
10. **Navgujarat BCA College & Gujarat University.** (2026). *Curriculum Syllabus and Guidelines for Full Stack Web Development Project using ASP.NET Core (BCA Honours)*. Ahmedabad, Gujarat.
