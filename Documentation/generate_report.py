import os
from docx import Document
from docx.shared import Pt, Inches
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.section import WD_SECTION

doc = Document()
st = doc.styles['Normal']
st.font.name = 'Times New Roman'
st.font.size = Pt(12)
for s in doc.sections:
    s.top_margin = Inches(1); s.bottom_margin = Inches(1)
    s.left_margin = Inches(1); s.right_margin = Inches(1)

def h(text, level=1):
    p = doc.add_heading(text, level=level)
    return p

def para(text):
    doc.add_paragraph(text)

def fig(path, caption):
    if os.path.exists(path):
        doc.add_picture(path, width=Inches(6))
    p = doc.add_paragraph(caption)
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER

# Cover
p = doc.add_paragraph('A PROJECT REPORT ON')
p.alignment = WD_ALIGN_PARAGRAPH.CENTER
p = doc.add_paragraph('CLOTHERP — Cloth ERP Management System')
p.alignment = WD_ALIGN_PARAGRAPH.CENTER
p.runs[0].bold = True
p.runs[0].font.size = Pt(16)
para('Submitted in partial fulfilment of the requirements for the award of the degree of')
para('Bachelor of Computer Applications (Honours)')
para('Course: Full Stack Web Development Project using ASP.NET Core')
para('PRESENTED BY\tSUBMITTED TO')
para('Gounder Sumit Nandkumar\tGujarat University')
para('BCA (Hons.)\tAhmedabad, Gujarat')
para('UNDER THE GUIDANCE OF')
para('Prof. Anjali Nimavat')
para('Assistant Professor, Navgujarat BCA College, Gandhinagar')

doc.add_page_break()
para('Navgujarat BCA College Gandhinagar')
para('Affiliated to Gujarat University — Ahmedabad, Gujarat')
para('CERTIFICATE')
para('This is to certify that the project report entitled "CLOTHERP — Cloth ERP Management System" is a bonafide record of the work carried out by Gounder Sumit Nandkumar at Navgujarat BCA College, Gandhinagar.')
para('Prof. Anjali Nimavat')
para('Project Guide')
para('Prof. DevrajSinh Jadav')
para('Principal In-Charge')

doc.add_page_break()
h('Acknowledgement', 1)
para('Completing this project has been a great learning experience. I thank the management of Navgujarat BCA College, Gandhinagar, Prof. Devrajsinh Jadav, Principal In-Charge, and my guide Prof. Anjali Nimavat for their support.')

doc.add_page_break()
h('Abstract', 1)
para('CLOTHERP is a clothing business ERP built as a static-file ASP.NET Core host with browser-based JavaScript and localStorage persistence. It provides modules for products, inventory, sales, purchases, customers, suppliers, estimates and reports.')

doc.add_page_break()
h('Table of Contents', 1)
for t in ['1. Introduction','2. Problem Statement','3. System Architecture','4. Modules','5. User Interface and Screenshots','6. Testing','7. Limitations','8. Future Enhancements','9. Conclusion','References']:
    para(t)

# Chapters
doc.add_page_break()
h('1. Introduction',1)
para('CLOTHERP is a web-based ERP for clothing businesses. The backend is an ASP.NET Core static file host (Program.cs, ClothERP.csproj targeting net10.0). All business logic runs in the browser using JavaScript with localStorage persistence.')

doc.add_page_break()
h('2. Problem Statement, Objectives and Scope',1)
para('Small clothing businesses lack integrated tools. Objectives: manage products/variants, inventory, sales, purchases, customers, suppliers, and reports in one place. Scope: client-side demo application; no central database.')

doc.add_page_break()
h('3. System Architecture and Project Structure',1)
para('Architecture: ASP.NET Core serves static HTML/JS/CSS from root (WebRootPath = "."). Data persists in browser localStorage. No server-side API or database.')
fig('D:/Cloth-ERP/documentation/assets/diagrams/arch.png','Figure 1: System architecture')

doc.add_page_break()
h('4. Modules',1)
para('Modules include Products, Inventory, Sales, Purchases, Customers, Suppliers, Estimates, Reports, Users/Roles (permissions.js).')
tbl = doc.add_table(rows=1, cols=3)
tbl.style = 'Table Grid'
hdr = tbl.rows[0].cells
hdr[0].text='Module'; hdr[1].text='Key Files'; hdr[2].text='Notes'
rows = [('Products','products.html, add-product.html, edit-product.html','Variant matrix'),('Inventory','inventory.html, stock-in.html','localStorage stock'),('Sales','sales.html, create-sale.html','GST invoicing'),('Purchases','purchases.html, create-purchase.html','PO workflow')]
for r in rows:
    cells = tbl.add_row().cells
    for i,v in enumerate(r): cells[i].text=v

hw = doc.add_table(rows=1, cols=2); hw.style='Table Grid'
hw.rows[0].cells[0].text='Hardware/Software'; hw.rows[0].cells[1].text='Requirement'
for r in [('OS','Windows 10+'),('Browser','Chrome/Edge'),('Runtime','.NET 10 SDK'),('IDE','VS Code')]:
    c=hw.add_row().cells; c[0].text=r[0]; c[1].text=r[1]


doc.add_page_break()
h('5. User Interface and Screenshots',1)
shots = [
 ('01_index.png','Index / Landing page'),
 ('02_login.png','Login page'),
 ('03_dashboard.png','Dashboard'),
 ('04_products.png','Products'),
 ('05_inventory.png','Inventory'),
 ('06_sales.png','Sales'),
 ('07_purchases.png','Purchases'),
 ('08_customers.png','Customers'),
 ('09_suppliers.png','Suppliers'),
 ('10_estimates.png','Estimates'),
 ('11_reports.png','Reports'),
]
n=1
for f,c in shots:
    path = 'D:/Cloth-ERP/documentation/assets/screenshots/'+f
    fig(path, f'Figure {n}: {c}')
    n+=1

doc.add_page_break()
h('6. Testing and Validation',1)
para('Build: dotnet build succeeded. App started on http://localhost:5000 and returned HTTP 200. Screenshots captured via headless Chrome.')

doc.add_page_break()
h('7. Limitations',1)
para('Client-side localStorage is device-specific, not a shared database. Demo authentication is browser-side only and not secure server-side auth. No automated tests.')

doc.add_page_break()
h('8. Future Enhancements',1)
para('Add backend database, server-side auth, APIs, and automated tests.')

doc.add_page_break()
h('9. Conclusion',1)
para('CLOTHERP demonstrates a comprehensive client-side ERP UI for clothing business operations.')

doc.add_page_break()
h('References',1)
para('Microsoft. ASP.NET Core documentation. https://learn.microsoft.com/aspnet/core/')
para('python-docx documentation. https://python-docx.readthedocs.io/')

out = 'D:/Cloth-ERP/documentation/CLOTHERP_Project_Report.docx'
doc.save(out)
print('saved', out)
