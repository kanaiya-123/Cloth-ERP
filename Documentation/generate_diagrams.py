"""
CLOTHERP - High-Resolution Architecture and Workflow Diagrams Generator
Creates clean, professional, publication-quality diagrams for the BCA Project Report.
"""
import os
from PIL import Image, ImageDraw, ImageFont

DIAGRAM_DIR = r"D:\Cloth-ERP\Documentation\assets\diagrams"
os.makedirs(DIAGRAM_DIR, exist_ok=True)

# Standard Fonts
FONT_TITLE = ImageFont.truetype(r"C:\Windows\Fonts\segoeuib.ttf", 24)
FONT_SUBTITLE = ImageFont.truetype(r"C:\Windows\Fonts\segoeui.ttf", 16)
FONT_HEAD = ImageFont.truetype(r"C:\Windows\Fonts\segoeuib.ttf", 15)
FONT_BODY = ImageFont.truetype(r"C:\Windows\Fonts\segoeui.ttf", 13)
FONT_BOLD = ImageFont.truetype(r"C:\Windows\Fonts\segoeuib.ttf", 13)
FONT_SMALL = ImageFont.truetype(r"C:\Windows\Fonts\segoeui.ttf", 11)

# Color Palette
NAVY_DARK = (15, 23, 42)
NAVY_PRIMARY = (30, 58, 138)
BLUE_ACCENT = (2, 132, 199)
BLUE_LIGHT = (239, 246, 255)
BLUE_BORDER = (147, 197, 253)
SLATE_BORDER = (203, 213, 225)
SLATE_BG = (248, 250, 252)
SLATE_TEXT = (51, 65, 85)
WHITE = (255, 255, 255)
GREEN_ACCENT = (16, 185, 129)
GREEN_BG = (236, 253, 245)
AMBER_ACCENT = (217, 119, 6)
AMBER_BG = (254, 243, 199)


def draw_card(draw, box, title, items, bg_color=WHITE, border_color=SLATE_BORDER, title_color=NAVY_DARK):
    x0, y0, x1, y1 = box
    draw.rounded_rectangle([x0, y0, x1, y1], radius=8, fill=bg_color, outline=border_color, width=2)
    # Header bar
    draw.rounded_rectangle([x0, y0, x1, y0 + 32], radius=8, fill=border_color)
    draw.rectangle([x0, y0 + 20, x1, y0 + 32], fill=border_color)
    draw.text((x0 + 12, y0 + 7), title, fill=WHITE, font=FONT_HEAD)
    
    curr_y = y0 + 40
    for item in items:
        draw.text((x0 + 14, curr_y), "• " + item, fill=SLATE_TEXT, font=FONT_BODY)
        curr_y += 22


def generate_sys_arch():
    width, height = 1100, 750
    img = Image.new("RGB", (width, height), WHITE)
    draw = ImageDraw.Draw(img)

    # Outer border & header banner
    draw.rectangle([0, 0, width, 65], fill=NAVY_DARK)
    draw.text((30, 12), "CLOTHERP System Architecture & Runtime Tier Topology", fill=WHITE, font=FONT_TITLE)
    draw.text((30, 42), "ASP.NET Core Static File Host  •  Browser ES6 Modular Services  •  LocalStorage State Engine", fill=(203, 213, 225), font=FONT_SUBTITLE)

    # 1. Host Tier
    draw.rounded_rectangle([40, 85, 1060, 185], radius=10, fill=SLATE_BG, outline=NAVY_PRIMARY, width=2)
    draw.rectangle([40, 85, 1060, 115], fill=NAVY_PRIMARY)
    draw.text((55, 92), "1. HOST & APPLICATION RUNTIME TIER (ASP.NET Core 10 Web Host)", fill=WHITE, font=FONT_HEAD)
    
    # 3 sub-blocks in host tier
    draw.rounded_rectangle([60, 125, 360, 175], radius=6, fill=WHITE, outline=BLUE_BORDER, width=1)
    draw.text((70, 132), "Kestrel High-Speed Web Server", fill=NAVY_PRIMARY, font=FONT_BOLD)
    draw.text((70, 152), "Listens on http://localhost:5000", fill=SLATE_TEXT, font=FONT_SMALL)

    draw.rounded_rectangle([390, 125, 710, 175], radius=6, fill=WHITE, outline=BLUE_BORDER, width=1)
    draw.text((400, 132), "Static File & Default Route Pipeline", fill=NAVY_PRIMARY, font=FONT_BOLD)
    draw.text((400, 152), "Program.cs sets WebRootPath = '.'", fill=SLATE_TEXT, font=FONT_SMALL)

    draw.rounded_rectangle([740, 125, 1040, 175], radius=6, fill=WHITE, outline=BLUE_BORDER, width=1)
    draw.text((750, 132), "Zero Server-Side State", fill=NAVY_PRIMARY, font=FONT_BOLD)
    draw.text((750, 152), "No MVC Controllers / No EF Core DB", fill=SLATE_TEXT, font=FONT_SMALL)

    # Downward connectors
    draw.line([550, 185, 550, 215], fill=BLUE_ACCENT, width=3)
    draw.polygon([(545, 215), (555, 215), (550, 225)], fill=BLUE_ACCENT)
    draw.text((565, 195), "HTTP GET Static Payloads (HTML / CSS / JS / Images)", fill=BLUE_ACCENT, font=FONT_SMALL)

    # 2. Browser Client Tier
    draw.rounded_rectangle([40, 230, 1060, 520], radius=10, fill=BLUE_LIGHT, outline=BLUE_ACCENT, width=2)
    draw.rectangle([40, 230, 1060, 260], fill=BLUE_ACCENT)
    draw.text((55, 237), "2. CLIENT BROWSER EXECUTION TIER (V8 / SpiderMonkey JavaScript Runtime)", fill=WHITE, font=FONT_HEAD)

    # Cards in Browser Tier
    draw_card(draw, (60, 275, 360, 500), "Presentation & UI Components", [
        "106 Semantic HTML5 Views",
        "assets/css/style.css Theme",
        "Sidebar (sidebar.js) & Topbar",
        "Role Switcher (roleSwitcher.js)",
        "EasyPrint Modal (easyPrintModal.js)",
        "Interactive Chart.js Dashboards",
        "Auth Guard (authGuard.js)"
    ], WHITE, NAVY_PRIMARY)

    draw_card(draw, (390, 275, 710, 500), "ES6 Domain Business Services", [
        "productService.js (Variant Matrices)",
        "inventoryService.js (Stock Balances)",
        "salesService.js & taxService.js (GST)",
        "purchaseWorkflowService.js (GRN)",
        "bomService.js & productionService.js",
        "accountingService.js (Double-Entry)",
        "stockTransferService.js (In-Transit)"
    ], WHITE, BLUE_ACCENT)

    draw_card(draw, (740, 275, 1040, 500), "Persistent Stores (Data Access)", [
        "productStore.js (Catalog & SKUs)",
        "inventoryStore.js (Stock / Movements)",
        "salesStore.js & customerStore.js",
        "purchaseStore.js & supplierStore.js",
        "accountingStore.js (COA & Vouchers)",
        "transferStore.js & warehouseStore.js",
        "saasStore.js & crmStore.js"
    ], WHITE, NAVY_DARK)

    # Downward connectors
    draw.line([890, 500, 890, 550], fill=GREEN_ACCENT, width=3)
    draw.polygon([(885, 550), (895, 550), (890, 560)], fill=GREEN_ACCENT)
    draw.text((680, 525), "Synchronous Read / Write JSON Serialization", fill=GREEN_ACCENT, font=FONT_BOLD)

    # 3. Local Storage Tier
    draw.rounded_rectangle([40, 565, 1060, 715], radius=10, fill=GREEN_BG, outline=GREEN_ACCENT, width=2)
    draw.rectangle([40, 565, 1060, 595], fill=GREEN_ACCENT)
    draw.text((55, 572), "3. LOCAL PERSISTENCE STORAGE TIER (Browser window.localStorage Engine)", fill=WHITE, font=FONT_HEAD)

    # Storage blocks
    keys = [
        ("clotherp_products", "Apparel Products & SKUs"),
        ("clotherp_inventory", "Variant Stock Balances"),
        ("clotherp_stock_movements", "Audit Trail of Transactions"),
        ("clotherp_sales", "Sales Orders & GST Invoices"),
        ("clotherp_purchases", "Purchase Orders & Shipments"),
        ("clotherp_accounts", "Chart of Accounts Hierarchy"),
        ("clotherp_journal_entries", "Double-Entry Balanced Postings"),
        ("clotherp_boms", "Manufacturing Recipes & WIP"),
    ]
    x_pos = 60
    y_pos = 610
    for key, desc in keys:
        draw.rounded_rectangle([x_pos, y_pos, x_pos + 230, y_pos + 42], radius=4, fill=WHITE, outline=GREEN_ACCENT, width=1)
        draw.text((x_pos + 8, y_pos + 6), key, fill=NAVY_DARK, font=FONT_BOLD)
        draw.text((x_pos + 8, y_pos + 24), desc, fill=SLATE_TEXT, font=FONT_SMALL)
        x_pos += 245
        if x_pos > 900:
            x_pos = 60
            y_pos += 50

    out_path = os.path.join(DIAGRAM_DIR, "sys_arch.png")
    img.save(out_path)
    print("Generated:", out_path)


def generate_module_nav():
    width, height = 1100, 720
    img = Image.new("RGB", (width, height), WHITE)
    draw = ImageDraw.Draw(img)

    draw.rectangle([0, 0, width, 65], fill=NAVY_PRIMARY)
    draw.text((30, 12), "CLOTHERP Functional Modules & Ecosystem Hierarchy", fill=WHITE, font=FONT_TITLE)
    draw.text((30, 42), "16 Comprehensive Enterprise Modules Spanning Apparel Operations, Accounting & SaaS", fill=(219, 234, 254), font=FONT_SUBTITLE)

    modules = [
        ("Catalog & Product Matrix", ["Categories, Brands, Colors, Sizes", "Matrix Builder (Size x Color)", "SKU & Barcode Generation", "Product Details & Variant Tabs"], (40, 85, 360, 220), NAVY_PRIMARY),
        ("Variant Stock & Inventory", ["Opening Stock & Valuations", "Stock IN / OUT (Negative Guard)", "Reconciliation & Adjustments", "Stock Movements Audit Trail"], (380, 85, 700, 220), BLUE_ACCENT),
        ("Procurement & Logistics", ["Supplier Directory & Vendor Terms", "PO Lifecycle & Matrix Builder", "GRN Inbound Goods Receiving", "Transporter & LR Tracking"], (720, 85, 1040, 220), NAVY_DARK),

        ("Sales & GST Invoicing", ["POS & Order Matrix Builder", "Real-Time Stock Checks", "GST Engine (CGST/SGST/IGST)", "Printable Tax Invoices"], (40, 240, 360, 375), NAVY_DARK),
        ("Returns & Exchanges", ["Sales Returns & Defect Grading", "Credit Note Generation", "Variant Exchanges (Price Delta)", "Supplier Purchase Debit Notes"], (380, 240, 700, 375), NAVY_PRIMARY),
        ("Multi-Depot Logistics", ["Branch Corporate Masters", "Warehouse Storage Bay Types", "Inter-Depot Stock Transfers", "In-Transit Consignment Audit"], (720, 240, 1040, 375), BLUE_ACCENT),

        ("Manufacturing & BOM", ["Garment Recipe Formulation", "Cutting Wastage Allowances", "Batch MRP Planning & Issues", "FG Quality Inspection & Intake"], (40, 395, 360, 530), BLUE_ACCENT),
        ("Financial & Accounting", ["Chart of Accounts (COA)", "Balanced Journal Entries", "Debtors / Creditors Ledgers", "Trial Balance, P&L, Balance Sheet"], (380, 395, 700, 530), NAVY_DARK),
        ("Job Work Outsourcing", ["Contractor Directory & Rates", "Job Orders & Piece Charges", "Raw Material Custody Tracking", "Partial Receiving Inspection"], (720, 395, 1040, 530), NAVY_PRIMARY),

        ("CRM & Sales Pipeline", ["Lead Capture & Duplicate Check", "6-Stage Kanban Deal Tracker", "Follow-up Reminders & Calls", "Multi-Channel Communications"], (40, 550, 360, 685), NAVY_PRIMARY),
        ("Business Intelligence", ["Executive KPI Dashboards", "Sales / Procurement Reports", "Inventory Valuation (FIFO)", "Receivables / Payables Aging"], (380, 550, 700, 685), BLUE_ACCENT),
        ("SaaS Multi-Tenancy", ["Tenant Provisioning Directory", "Starter / Pro / Enterprise Tiers", "Active Quotas & Capacity Meters", "System Diagnostics & Audit Logs"], (720, 550, 1040, 685), NAVY_DARK),
    ]

    for title, items, box, color in modules:
        draw_card(draw, box, title, items, bg_color=WHITE, border_color=color)

    out_path = os.path.join(DIAGRAM_DIR, "module_nav.png")
    img.save(out_path)
    print("Generated:", out_path)


def generate_order_lifecycle():
    width, height = 1100, 700
    img = Image.new("RGB", (width, height), WHITE)
    draw = ImageDraw.Draw(img)

    draw.rectangle([0, 0, width, 65], fill=NAVY_DARK)
    draw.text((30, 12), "CLOTHERP Order Lifecycle & Stock Movement Workflow", fill=WHITE, font=FONT_TITLE)
    draw.text((30, 42), "End-to-End Inbound Procurement, Inventory Intake, Sales Fulfillment & Returns", fill=(203, 213, 225), font=FONT_SUBTITLE)

    # Swimlanes / Phases
    phases = [
        ("Phase 1: Procurement (Inbound)", (40, 85, 530, 365), [
            ("1. Create Purchase Order", "Select Supplier, Variant Matrix, Quantities & Agreed Unit Cost."),
            ("2. Transporter Dispatch", "Enter Transporter Name, LR Consignment Docket & Vehicle No."),
            ("3. Goods Received Note (GRN)", "Receive Physical Goods, Inspect Quantities, Flag Shortages."),
            ("4. Automated Stock IN", "inventoryService credits variant inventory & logs STOCK_IN ledger.")
        ], NAVY_PRIMARY),
        ("Phase 2: Sales Fulfillment (Outbound)", (570, 85, 1060, 365), [
            ("1. Create Sales Order", "Select Customer, Pick Product Variants, Enforce Live Stock Check."),
            ("2. GST Calculation Engine", "Apply CGST+SGST (Intra-state) or IGST (Inter-state) based on state."),
            ("3. Invoice & Stock OUT", "Generate Tax Invoice, auto-deduct stock & log STOCK_OUT ledger."),
            ("4. Order Tracking Timeline", "Customer tracking checkpoints: Placed -> Packed -> Dispatched.")
        ], BLUE_ACCENT),
        ("Phase 3: Returns & Quality Inspection", (40, 395, 530, 665), [
            ("1. Customer Return Request", "Validate against original invoice line items & return period."),
            ("2. Physical Inspection", "Classify as Restockable (Stock IN) or Damaged (Quarantine)."),
            ("3. Credit Note / Refund", "Issue Credit Note voucher or disburse Cash/Bank refund.")
        ], AMBER_ACCENT),
        ("Phase 4: Garment Exchanges & Job Work", (570, 395, 1060, 665), [
            ("1. Exchange Variant Selection", "Select replacement variant, calculate Price Differential."),
            ("2. Dual Inventory Adjustment", "Restock returned item (IN), deduct replacement item (OUT)."),
            ("3. Job Work Outsourcing", "Issue fabric to Job Worker, track custody, intake finished garment.")
        ], GREEN_ACCENT)
    ]

    for title, box, steps, color in phases:
        x0, y0, x1, y1 = box
        draw.rounded_rectangle([x0, y0, x1, y1], radius=8, fill=WHITE, outline=color, width=2)
        draw.rounded_rectangle([x0, y0, x1, y0 + 32], radius=8, fill=color)
        draw.rectangle([x0, y0 + 20, x1, y0 + 32], fill=color)
        draw.text((x0 + 14, y0 + 7), title, fill=WHITE, font=FONT_HEAD)

        curr_y = y0 + 44
        for step_title, step_desc in steps:
            draw.text((x0 + 16, curr_y), step_title, fill=NAVY_DARK, font=FONT_BOLD)
            draw.text((x0 + 16, curr_y + 18), step_desc, fill=SLATE_TEXT, font=FONT_SMALL)
            curr_y += 42
            if step_title != steps[-1][0]:
                draw.line([x0 + 35, curr_y - 4, x0 + 35, curr_y + 2], fill=color, width=2)

    out_path = os.path.join(DIAGRAM_DIR, "order_lifecycle.png")
    img.save(out_path)
    print("Generated:", out_path)


def generate_data_flow():
    width, height = 1100, 720
    img = Image.new("RGB", (width, height), WHITE)
    draw = ImageDraw.Draw(img)

    draw.rectangle([0, 0, width, 65], fill=NAVY_PRIMARY)
    draw.text((30, 12), "CLOTHERP LocalStorage Data Entities & Relational Schema Flow", fill=WHITE, font=FONT_TITLE)
    draw.text((30, 42), "Client-Side JSON Collections, Foreign Key References, and Audit Trail Bindings", fill=(219, 234, 254), font=FONT_SUBTITLE)

    entities = [
        ("clotherp_products", ["id: PK (PRD-0001)", "name, categoryId, brandId", "basePrice, gstRate", "variants: Array[Color x Size]"], (40, 85, 340, 240), NAVY_PRIMARY),
        ("clotherp_inventory", ["id: PK (INV-0001)", "productId: FK -> products", "sku: Unique Variant Key", "warehouseId: FK -> warehouses", "quantity: Current Balance"], (380, 85, 680, 240), BLUE_ACCENT),
        ("clotherp_stock_movements", ["id: PK (MOV-0001)", "sku: FK -> inventory", "type: IN / OUT / TRF / ADJ", "referenceId: PO / INV / TRF", "quantity, previousQty, newQty"], (720, 85, 1040, 240), GREEN_ACCENT),

        ("clotherp_suppliers", ["id: PK (SUP-0001)", "name, gstin, phone, email", "state, city, creditDays", "outstandingPayables: Balance"], (40, 260, 340, 415), NAVY_DARK),
        ("clotherp_purchases", ["id: PK (PO-2026-0001)", "supplierId: FK -> suppliers", "items: Array[sku, qty, cost]", "subtotal, cgst, sgst, igst", "status: DRAFT / RECEIVED"], (380, 260, 680, 415), BLUE_ACCENT),
        ("clotherp_transfers", ["id: PK (TRF-2026-0001)", "fromWarehouseId, toWarehouseId", "items: Array[sku, qty]", "status: DISPATCHED / RECEIVED", "transporter, lrNumber"], (720, 260, 1040, 415), AMBER_ACCENT),

        ("clotherp_customers", ["id: PK (CUST-0001)", "name, phone, gstin, state", "creditLimit, paymentTerms", "outstandingReceivables"], (40, 435, 340, 590), NAVY_DARK),
        ("clotherp_sales", ["id: PK (INV-2026-0001)", "customerId: FK -> customers", "items: Array[sku, qty, price]", "taxSummary: CGST, SGST, IGST", "status: CONFIRMED / DELIVERED"], (380, 435, 680, 590), NAVY_PRIMARY),
        ("clotherp_boms", ["id: PK (BOM-2026-0001)", "finishedProductId: FK -> products", "rawMaterials: Array[sku, qty]", "cuttingWastagePercent", "totalEstimatedCost"], (720, 435, 1040, 590), GREEN_ACCENT),

        ("clotherp_accounts", ["id: PK (ACC-1001)", "accountName, accountType", "classification: ASSET / LIABILITY", "currentBalance"], (40, 610, 530, 700), NAVY_PRIMARY),
        ("clotherp_journal_entries", ["id: PK (JV-2026-0001)", "voucherDate, referenceNumber", "lines: Array[accountId, debit, credit]", "Enforce: Sum(Debit) == Sum(Credit)"], (570, 610, 1040, 700), NAVY_DARK),
    ]

    for title, fields, box, color in entities:
        x0, y0, x1, y1 = box
        draw.rounded_rectangle([x0, y0, x1, y1], radius=6, fill=WHITE, outline=color, width=2)
        draw.rounded_rectangle([x0, y0, x1, y0 + 26], radius=6, fill=color)
        draw.rectangle([x0, y0 + 16, x1, y0 + 26], fill=color)
        draw.text((x0 + 10, y0 + 5), title, fill=WHITE, font=FONT_HEAD)

        curr_y = y0 + 32
        for f in fields:
            draw.text((x0 + 12, curr_y), f, fill=SLATE_TEXT, font=FONT_SMALL)
            curr_y += 18

    out_path = os.path.join(DIAGRAM_DIR, "data_flow.png")
    img.save(out_path)
    print("Generated:", out_path)


if __name__ == "__main__":
    generate_sys_arch()
    generate_module_nav()
    generate_order_lifecycle()
    generate_data_flow()
    print("All diagrams generated successfully.")
