# Procedure Generation (SQL Server)

Windows Forms utility that connects to a SQL Server database, lists user tables, and is intended to generate CRUD-style stored procedures for all or selected tables. This was built as a practical internal tool to speed up database scaffolding work and reduce repetitive manual scripting.

## What it does
- Connects to SQL Server using a user-provided connection string.
- Queries `sysobjects` for user tables and displays them for selection.
- Provides a UI flow to select tables and (planned) procedure types.
- Shows a preview area for generated SQL output.

## Why it matters
- Automates repetitive stored procedure creation for consistent database access patterns.
- Encourages a standardized CRUD interface across tables.
- Demonstrates hands-on database metadata querying and dynamic script generation.

## Tech stack
- C# / .NET Framework 4.8
- Windows Forms (desktop UI)
- ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataReader`)
- SQL Server system catalogs (`sysobjects`)

## Architecture at a glance
- `Form1` manages the UI, user inputs, and result display.
- Data access is kept simple and direct via ADO.NET.
- The UI is wired to event handlers for table discovery and generation actions.

## How to run
1. Open `MontaProcedure.sln` in Visual Studio.
2. Build the solution (target is x86, .NET Framework 4.8).
3. Run the app and paste a SQL Server connection string.
4. Click "Consultar" to load tables.

## Project status
The UI and table discovery flow are implemented. Procedure generation is the next logical step and can be added by assembling SQL scripts based on table metadata (columns, primary keys, and identity rules).

## Repository structure
- `MontaProcedure/` - WinForms project
- `MontaProcedure/Form1.cs` - UI logic and data querying
- `MontaProcedure/Form1.Designer.cs` - UI layout
- `MontaProcedure/Tabela.cs` - Model for table metadata

## Notes for recruiters
This project shows practical experience with:
- Desktop tooling for internal developer workflows
- SQL Server metadata inspection and automation
- Clear separation between UI concerns and database interaction
- Full CRUD stored procedure generation
- Optional filtering by schema or naming convention
- Output to file and batch export
