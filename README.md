# Grocery Store Inventory Management System

This project was developed for SE211: Introduction to Database Systems. It is a C# Windows Forms application connected to a SQL Server database. The working application focuses on product management and demonstrates database retrieval and update operations through a graphical interface.

## What the Application Does

- Connects to a local SQL Server Express database.
- Loads product records into a Windows Forms `DataGridView`.
- Adds new products.
- Searches products by name.
- Updates product name and price by product ID.
- Deletes products by product ID.

## Technologies Used

- C#
- Windows Forms
- .NET Framework 4.7.2
- SQL Server Express
- SQL Server Management Studio
- Visual Studio Community

## Required Software

Install these before running the project:

1. Visual Studio Community
   - Include the `.NET desktop development` workload.
2. SQL Server Express
3. SQL Server Management Studio

## Project Files

```text
GroceryStoreInventory.slnx
GroceryStoreInventory/
  App.config
  Form1.cs
  Form1.Designer.cs
  Program.cs
  GroceryStoreInventory.csproj
DatabaseSetup.sql
LoadFilteredProducts.sql
```

`DatabaseSetup.sql` creates the database and a starter `Products` table.

`LoadFilteredProducts.sql` inserts the larger product list used for testing.

## Database Setup

Open SQL Server Management Studio and connect to:

```text
.\SQLEXPRESS
```

Use Windows Authentication.

Run this script first:

```text
DatabaseSetup.sql
```

This creates:

```text
GroceryStoreDB
dbo.Products
```

Then optionally run:

```text
LoadFilteredProducts.sql
```

This loads 71 product records into `dbo.Products`.

Do not run `LoadFilteredProducts.sql` more than once unless duplicate product rows are acceptable.

## Connection String

The database connection is stored in:

```text
GroceryStoreInventory\App.config
```

Default connection:

```xml
connectionString="Server=.\SQLEXPRESS;Database=GroceryStoreDB;Trusted_Connection=True;"
```

If your SQL Server instance has a different name, update only the `Server` value.

Common alternatives:

```text
localhost\SQLEXPRESS
(localdb)\MSSQLLocalDB
```

## How to Run

1. Open Visual Studio.
2. Select `Open a project or solution`.
3. Open:

```text
GroceryStoreInventory.slnx
```

4. Click the green `Start` button.
5. The app should show `Connected successfully!`.
6. Click `Load Product` to display the product records.

## Manual Test Plan

Use these checks to confirm the project works.

| Test | Steps | Expected Result |
|---|---|---|
| Connect | Start the app | Message box says `Connected successfully!` |
| Load products | Click `Load Product` | Products appear in the grid |
| Add product | Enter name, price, category ID, supplier ID, then click `Add Product` | Product is inserted and shown after reload |
| Search | Enter part of a product name and click `Search` | Matching products display |
| Update | Enter product ID, new name, new price, then click `Update Product` | Product row changes |
| Delete | Enter product ID and click `Delete` | Product row is removed |

## Example Test Product

```text
Product Name: Organic Grape Tomatoes
Price: 3.99
Category ID: 2
Supplier ID: 1
```

## Troubleshooting

If the app cannot connect:

- Confirm SQL Server Express is installed and running.
- Confirm SSMS can connect to `.\SQLEXPRESS`.
- Confirm `DatabaseSetup.sql` was run successfully.
- Confirm `GroceryStoreDB` exists under Databases in SSMS.
- Confirm the `App.config` connection string matches your SQL Server instance.

If the form designer does not load:

- Open Visual Studio Installer.
- Modify Visual Studio Community.
- Make sure `.NET desktop development` is installed.

## Notes on Scope

The database design phase planned a larger grocery inventory system with products, categories, suppliers, employees, inventory, sales, and sale items. The final working Windows Forms application demonstrates the product-management portion of that design using SQL Server.

## Authors

SE211 Group 1
