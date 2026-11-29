# MySQL setup

The API now uses the Pomelo EF Core provider for MySQL. The first API start creates the database tables and inserts the starter accounts.

## Start the project

1. Start the MySQL service. For XAMPP, start **MySQL** from the XAMPP Control Panel.
2. Check the connection string in `Inventory.API/appsettings.json`. The default is `localhost:3306`, database `inventorydb`, user `root`, and a blank password. Change the user or password there if your local MySQL setup uses different credentials.
3. In Visual Studio, run the **Run Inventory (API + Web)** solution launch profile. This starts both the API and the web app.

The database named `inventorydb` is created automatically if it does not exist. The starter accounts are configured in `Inventory.API/appsettings.Development.json`:

- Admin: `admin@inventa.local` / `Admin123!ChangeMe`
- Employee: `employee@inventa.local` / `Employee123!ChangeMe`

Accounts are only added when their email is not already in the database. Changing the seed password in configuration does not reset an existing account password.

## Existing SQL Server data

The SQL Server migrations are retained in the project but excluded from the MySQL migration assembly. They cannot be applied to MySQL. The new MySQL database starts with the current entity schema and seeded accounts; existing SQL Server records are not copied automatically. Export and import those records separately if you need to keep them.
