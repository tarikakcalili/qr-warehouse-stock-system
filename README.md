# QR Warehouse Stock System

**Web-based stock management system**. Enables operators to manage warehouse products efficiently with QR code generation and scanning for easy tracking.

---

## Users
- Operators

---

## Technology Stack
- **Backend:** ASP.NET Core MVC, Controllers, Services, EF Core, Data + Migrations  
- **Frontend:** Razor View Engine, Bootstrap, CSS  
- **Database:** Microsoft SQL Server  
- **QR Code Operations:** QRCoder, html5-qrcode (camera scanning)  
- **Rendering:** Server-Side Rendering (SSR)  

---

## Features

- **Product Registration:** Users can enter product name and type; the system automatically records the creation date.  
- **Product List:** Displays products with ID, name, type, and creation date.  
- **QR Code Generation:** Converts text into a QR code for display.  
- **QR Code Scanning:** Opens the camera to scan a QR code.  
  - If the scanned product ID does not exist, an error message is displayed.  
  - If it exists, product name, type, and creation date are shown.  
  - “Add Product” / “Remove Product” buttons update the store database accordingly.  
- **Warehouse Records:** Displays storeId, productId, section, entry and exit dates for stored products.  
- **Section Management:** Allows creating new sections and viewing existing sections.  

---

## Installation and Running

1. Clone the repository or download ZIP:  
	```bash
	git clone https://github.com/tarikakcalili/qr-warehouse-stock-system.git

2. Open the solution file (.sln) in Visual Studio.

3. Restore NuGet packages:
	In Visual Studio: Tools > NuGet Package Manager > Restore Packages

4. Apply migrations to the database:
	```bash
	Update-Database

5. Run the project and open it in a browser (allow camera access for QR code scanning).