# Contoso Parts Unlimited — Order Management System

> **This is a legacy WinForms application that needs to be modernized.**

## Company Background

**Contoso Parts Unlimited** is a mid-size industrial parts distributor serving manufacturing companies across the US. They manage ~15 active customer accounts and a catalog of 25+ industrial parts (bearings, motors, pumps, valves, fasteners). The company has been using this homegrown order management system since 2018.

## Current State (Legacy System)

### Architecture
- **WinForms desktop application** (.NET 8, originally .NET Framework 4.5)
- **SQLite database** (originally SQL Server Express on `CONTOSO-SQL01\SQLEXPRESS`)
- **Single-user** — runs on one PC at the reception desk
- **No API layer** — UI talks directly to database via raw SQL strings
- **Global mutable state** — configuration and session data in static `Globals` class

### Features
| Tab | Description |
|-----|-------------|
| Dashboard | KPI cards (customers, active orders, revenue, low stock alerts), low stock grid, recent orders |
| Customers | Customer CRUD with search, company/contact info management |
| Inventory | Parts catalog with category filtering, stock tracking, reorder level alerts |
| Orders | Order creation with line items, status tracking (Pending → Processing → Shipped → Delivered) |
| Reports | Sales summary, inventory report, order status, monthly revenue with CSV export |

### Known Issues & Technical Debt

#### Critical
- **SQL injection everywhere** — all queries use string concatenation, no parameterized queries
- **No authentication** — anyone who opens the app has full access
- **No error handling** — bare try/catch that swallows exceptions and prints to console
- **Global mutable state** — `Globals.cs` holds app config, user session, and runtime state in static fields
- **No unit tests** — zero test coverage
- **No separation of concerns** — `Database.cs` is a 350+ line god class mixing data access, business logic, and SQL

#### High
- **Hardcoded business rules** — tax rate, shipping, thresholds all hardcoded in `Globals.cs`
- **No audit trail** — no logging of who changed what and when
- **Date handling** — dates stored as `MM/dd/yyyy` strings, not proper date types
- **No data validation** — minimal input validation in dialogs
- **No database constraints** — no foreign keys, no indexes, no unique constraints
- **Stock can go negative** — overselling is silently clamped to 0
- **Duplicate line items** — adding same part twice creates duplicate rows instead of updating quantity

#### Medium
- **Single-user only** — no concurrency handling, no multi-user support
- **No configuration file** — everything hardcoded in `Globals.cs`
- **CSV export is naive** — doesn't handle commas in data properly (replaces with semicolons)
- **No data backup** — SQLite file sits in the app directory with no backup strategy
- **Reports are basic** — no charts, no drill-down, no scheduling
- **Comments reference former employees** — Jim (built it, left), Dave (maintains it), Karen (accounting)

## Running the Application

### Prerequisites
- Windows 10/11 or Windows Server 2019+
- .NET 8 SDK

### Build & Run

```powershell
# Clone the repo
git clone https://github.com/yubin-jee/contoso-order-mgmt.git
cd contoso-order-mgmt

# Build
dotnet build

# Run the WinForms GUI
dotnet run --project src\ContosoOrderMgmt

# Or run in console/headless mode (for CI or servers without display)
dotnet run --project src\ContosoOrderMgmt -- --console
```

The database (`contoso.db`) is created automatically on first run with seed data:
- 15 customer accounts (Acme Manufacturing, Stark Industries, Wayne Enterprises, etc.)
- 25 industrial parts across 9 categories
- 20 historical orders with line items in various statuses

### Console Mode Output
Console mode (`--console`) exercises the full data layer and prints:
- Dashboard stats (customers, orders, revenue, low stock)
- Full customer listing
- Low stock alerts
- Recent orders
- Sales summary by customer
- Full inventory report
- Order status breakdown

## Directory Structure

```
contoso-order-mgmt/
├── README.md                              # This file
├── ContosoOrderMgmt.sln                   # Visual Studio solution
├── src/
│   └── ContosoOrderMgmt/
│       ├── ContosoOrderMgmt.csproj        # Project file (.NET 8, WinForms)
│       ├── Program.cs                     # Entry point (GUI + console mode)
│       ├── Globals.cs                     # Global state & config (anti-pattern)
│       ├── Database.cs                    # All SQL operations (god class)
│       ├── MainForm.cs                    # Main WinForms UI (god form)
│       ├── CustomerDialog.cs              # Customer add/edit dialog
│       ├── PartDialog.cs                  # Part add dialog
│       └── NewOrderDialog.cs              # New order dialog
└── data/                                  # Data directory (placeholder)
```

## Migration Objectives

The goal is to modernize this legacy system. Key migration requirements:

### 1. Architecture Modernization
- Migrate from WinForms to a web application (Blazor, React, or Angular)
- Add a proper REST API layer (ASP.NET Core Web API)
- Implement repository pattern and dependency injection
- Replace global state with proper configuration (appsettings.json, Options pattern)
- Add proper authentication and authorization (ASP.NET Core Identity or Azure AD)

### 2. Data Layer Improvements
- Replace raw SQL string concatenation with Entity Framework Core or Dapper
- Add parameterized queries to prevent SQL injection
- Add proper database constraints (PKs, FKs, indexes, unique constraints)
- Migrate date storage from strings to proper datetime types
- Add audit trail / change tracking
- Implement proper concurrency handling

### 3. Business Logic
- Extract business rules into a service layer
- Implement proper inventory management (prevent overselling, backorder support)
- Add order workflow engine with state machine
- Implement proper tax calculation service
- Add configurable shipping rates

### 4. Testing & Quality
- Add unit test suite (xUnit or NUnit)
- Add integration tests for data access
- Add UI/E2E tests (Playwright or Selenium)
- Implement CI/CD pipeline
- Add code quality checks (SonarQube, StyleCop)

### 5. Operational Excellence
- Add structured logging (Serilog)
- Add health checks and monitoring
- Implement proper error handling and user-friendly error messages
- Add database migrations (EF Core Migrations)
- Add backup and disaster recovery strategy

## Seed Data Summary

| Entity | Count | Notes |
|--------|-------|-------|
| Customers | 15 | Mix of fictional companies |
| Parts | 25 | Industrial parts across 9 categories |
| Orders | 20 | Various statuses: Pending(7), Processing(3), Shipped(3), Delivered(6), Cancelled(1) |
| Order Details | ~40 | Line items across all orders |
| Total Revenue | ~$15,270 | Across all non-cancelled orders |
| Low Stock Items | 2 | Oil Seal TC and Thrust Bearing below reorder level |
