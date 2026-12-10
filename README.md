# Subin Management System

A Windows desktop application for managing a small trading or retail business: staff, suppliers, products, customers, stock imports, sales orders and payments.

Built for an OOAD (Object-Oriented Analysis and Design) course project.

**Tech stack:** C# · Windows Forms · .NET Framework 4.7.2 · SQL Server (Express) · stored procedures

## Features

- **Dashboard** with a summary of the business
- **Master data**: staff, suppliers, products, customers
- **Imports (stock in)** with import details. An import starts as *Draft*, adds stock to products, then becomes *Confirmed*. Only an Admin can cancel a confirmed import, which reverses the stock.
- **Orders (sales)** with order details. Orders reduce product stock, and the total is recalculated from the lines.
- **Payments** linked to an order. Overpayment is blocked.
- **Reports**: import report and order report
- **Security**: login and registration with 3 roles (Admin, Manager, Staff), a login audit and an action audit log

## Roles

| Role | Can do |
|---|---|
| Admin | Everything, including deleting records and cancelling a confirmed import |
| Manager | Add and edit data, edit or remove order and import lines, edit payments |
| Staff | Basic data entry and viewing |

## Run it

**Requirements:** Windows 10/11, SQL Server Express (instance `SQLEXPRESS`), Visual Studio 2022 to build.

1. **Create the database**: double-click `1_Database/Setup_Database.bat`, or open `1_Database/M1DB2026_Setup.sql` in SSMS and press F5. Running it again resets the data.
2. **Build and run**: open `3_SourceCode/Subin Management System.sln` in Visual Studio 2022, restore NuGet packages, and press F5.
3. **Log in** with a sample account:

| Username | Password | Role |
|---|---|---|
| subin | admin | Admin |
| manager | mgr | Manager |
| staff | staff | Staff |

If your SQL Server name is different, change the connection string in `3_SourceCode/Subin Management System/App.config`:

    Server=localhost\SQLEXPRESS;Database=M1DB2026;Integrated Security=True;

A ready-to-run `.exe` is available under **Releases**.

## Notes

This is a classroom prototype. Passwords are stored as plain text in `tbUsers`; a real system should hash them. The sample data is made up.

## Author

Sok Raksa (Su Bin) · Telegram 070 943 999
