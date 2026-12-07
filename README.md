![CarGallery project cover](assets/project-cover.svg)

# CarGallery (`OtoGaleriCCC`)

## Project Overview

**CarGallery** (Visual Studio solution: `OtoGaleriCCC`) is a web-based automotive dealership management application developed as a university coursework project using **ASP.NET MVC 5 (.NET Framework 4.7.2)**, **Entity Framework 5.0 (Database-First)**, and **Microsoft SQL Server**.

The application was designed to manage a dealership's vehicle inventory, separate customer records into buyers and sellers through a shared relational table, and record basic vehicle purchase/sale operations through a Razor and Bootstrap web interface.

> **Portfolio Note:** This repository preserves the original academic implementation for archival and portfolio presentation purposes without modernizing or refactoring the original codebase. Known limitations and partially implemented modules are documented transparently in the [Known Limitations](#known-limitations) section.

---

## Features

### Vehicle Management (`Cars`)
- **Inventory Listing (`Home/Cars`):** Displays all vehicles with brand, model, license plate, year, engine capacity, color, price, sale status (`Satıldı` / `Satılık`), acceptance date, and sale date.
- **Vehicle Registration (`Home/AddCar`):** Adds new vehicles with client-side JavaScript validation, CSRF protection (`[ValidateAntiForgeryToken]`), automatic acceptance timestamping (`AcceptDate`), and buyer/seller ID assignment.
- **Vehicle Editing (`Home/EditCar`):** Updates price, sale status (`IsSold`), and condition (`IsBrandNew`) while locking core vehicle identity fields (`Brand`, `Model`, `Plate`, `Year`, `EngineCapacity`, `Color`) as read-only on the client. Automatically sets or resets `SoldDate` based on `IsSold` changes and switches `IsBrandNew` to `false` when marked as sold.
- **Vehicle Deletion (`Home/DeleteCar`):** Provides a confirmation screen displaying vehicle details before removing the record.

### People Management (`Buyers` & `Sellers`)
- **Role-Filtered Views (`Home/Buyers`, `Home/Sellers`):** Queries the unified `People` table by `StateId` (`1` for buyers, `2` for sellers) to display dedicated customer lists.
- **Person Registration (`Home/AddPeople`):** Creates new buyer or seller records with client-side JavaScript validation and CSRF protection (`[ValidateAntiForgeryToken]`).
- **Person Editing (`Home/EditPerson`):** Updates customer details and buyer/seller classification (`StateId`), redirecting to the corresponding list afterward.
- **Person Deletion (`Home/DeletePerson`):** Displays a confirmation summary before deleting a person record.

### Authentication & Transaction Modules (Partial / Prototype)
- **Landing & Login (`Home/Index`, `Home/Login`, `Home/Page`, `Home/Logout`):** Includes a showcase landing page, a login form validating credentials against the `Users` table via parameterized SQL, a dashboard navigation view (`Page`), and a logout action clearing session/cookie headers.
- **Purchase & Sale Flows (`Home/Purchase`, `Home/Sale`, `Home/SaleSuccess`):** Prototype views and controller actions intended to record vehicle sales and update `Cars` and `Transactions`. *(See [Known Limitations](#known-limitations) for current parameter and binding mismatches.)*

---

## Technology Stack

| Layer | Technology / Package | Version |
|---|---|---|
| **Runtime & Language** | C# / .NET Framework | `v4.7.2` |
| **Web Framework** | ASP.NET MVC (`Microsoft.AspNet.Mvc`, `.tr`) | `5.2.9` |
| **View Engine** | ASP.NET Razor (`Microsoft.AspNet.Razor`, `.tr`) | `3.2.9` |
| **Web Pages** | ASP.NET WebPages (`Microsoft.AspNet.WebPages`, `.tr`) | `3.2.9` |
| **ORM** | Entity Framework (Database-First EDMX 3.0) | `5.0.0` |
| **Compiler Platform** | `Microsoft.CodeDom.Providers.DotNetCompilerPlatform` | `2.0.1` |
| **Web Infrastructure** | `Microsoft.Web.Infrastructure` | `2.0.1` |
| **Database** | Microsoft SQL Server (`System.Data.SqlClient`) | SQL Server (EDMX manifest `2008`) |
| **Frontend (CDN)** | Bootstrap `4.5.2`, jQuery `3.5.1` (slim), Font Awesome `5.15.4`, Google Fonts (`Poppins`) | CDN-hosted |

---

## System Architecture

The application follows a classic **monolithic ASP.NET MVC 5** architecture within a single web project (`OtoGaleriCCC`):

- **Routing & Startup:** `Global.asax.cs` registers routes via `App_Start/RouteConfig.cs` using the default `{controller}/{action}/{id}` pattern targeting `Home/Index`.
- **Presentation Layer (`Views/`):** Uses Razor views with a shared layout (`Views/Shared/_Layout.cshtml` applied via `Views/_ViewStart.cshtml`) and inline JavaScript for client-side form checks.
- **Controller Layer (`Controllers/HomeController.cs`):** Centralizes all 19 action methods covering landing/login, vehicle CRUD, buyer/seller CRUD, and purchase/sale flows, following the **Post-Redirect-Get (PRG)** pattern after form submissions.
- **Data Access Layer (`Models/` — Hybrid Approach):**
  - **Entity Framework Database-First:** `Models/Deneme.edmx` defines the storage (SSDL), conceptual (CSDL), and mapping (MSL) models. T4 templates (`Deneme.Context.tt` and `Deneme.tt`) generate the `AutoGalleryEntities2` `DbContext` and POCO entity classes (`Cars`, `People`, `Sales`, `State`, `Transactions`, `Users`).
  - **ORM + Parameterized Raw SQL:** The controller combines Entity Framework `DbSet` operations (`ToList`, `Find`, `Add`, `Remove`, `SaveChanges`) with parameterized raw SQL calls (`DbSet.SqlQuery` and `Database.ExecuteSqlCommand` using `SqlParameter` placeholders such as `@name`, `@password`, `@id`, `@Brand`, and `@p0`) rather than string concatenation.

```mermaid
flowchart LR
    Browser["Client Browser<br/>(HTML5 / Bootstrap 4 / Vanilla JS)"]
    IIS["IIS Express & Routing<br/>(Global.asax / RouteConfig)"]
    Controller["HomeController<br/>(Auth, Cars, People, Purchase/Sale)"]
    Views["Razor Views<br/>(_Layout.cshtml + Views/Home/*.cshtml)"]
    Context["AutoGalleryEntities2 (DbContext)<br/>(Deneme.edmx + T4 POCO Models)"]
    Hybrid["Hybrid Data Access<br/>(EF DbSet CRUD + Parameterized SQL)"]
    DB[("Microsoft SQL Server<br/>(AutoGallery Database)")]

    Browser -->|"HTTP GET / POST"| IIS
    IIS --> Controller
    Controller -->|"Model / ViewBag"| Views
    Views -->|"Rendered HTML"| Browser
    Controller --> Context
    Context --> Hybrid
    Hybrid -->|"System.Data.SqlClient"| DB
```

---

## Database Design

The relational schema is defined in `OtoGaleriCCC/Models/Deneme.edmx` (Storage Model / SSDL) for a SQL Server database named `AutoGallery`. It consists of **6 tables** and **9 foreign key relationships**:

```mermaid
erDiagram
    State ||--o{ People : "FK_People_State"
    People ||--o{ Cars : "FK_Cars_BuyerId"
    People ||--o{ Cars : "FK_Cars_SellerId"
    Cars ||--o{ Transactions : "FK__Transacti__CarId__5CD6CB2B"
    People ||--o{ Transactions : "FK__Transacti__Buyer__5EBF139D"
    People ||--o{ Transactions : "FK__Transacti__Selle__5DCAEF64"
    Cars ||--o{ Sales : "FK__Sales__CarId__3E52440B"
    People ||--o{ Sales : "FK__Sales__BuyerId__403A8C7D"
    People ||--o{ Sales : "FK__Sales__SellerId__3F466844"

    State {
        int Id PK
        nvarchar Name
    }

    People {
        int Id PK
        nvarchar FirstName
        nvarchar LastName
        nvarchar Phone
        char Gender
        int Age
        int StateId FK
    }

    Cars {
        int Id PK
        nvarchar Brand
        nvarchar Model
        nvarchar Plate
        int Year
        decimal EngineCapacity
        nvarchar Color
        decimal Price
        bit IsSold
        date AcceptDate
        date SoldDate
        bit IsBrandNew
        int SellerId FK
        int BuyerId FK
    }

    Transactions {
        int Id PK
        int CarId FK
        int SellerId FK
        int BuyerId FK
        datetime SaleDate
        decimal SalePrice
    }

    Sales {
        int Id PK
        int CarId FK
        int SellerId FK
        int BuyerId FK
        date SaleDate
        decimal SalePrice
    }

    Users {
        int Id PK
        nvarchar Username
        nvarchar Password
    }
```

### Schema Summary (`Deneme.edmx`)

| Table | Key Columns & SQL Types | Role in Application |
|---|---|---|
| `State` | `Id` (`int`, Identity), `Name` (`nvarchar(50)`, NOT NULL) | Lookup table classifying `People` (`1` = Buyer, `2` = Seller by convention in `HomeController.cs`). |
| `People` | `Id` (`int`, Identity), `FirstName` (`nvarchar(50)`, NN), `LastName` (`nvarchar(50)`, NN), `Phone` (`nvarchar(15)`), `Gender` (`char(1)`), `Age` (`int`), `StateId` (`int`, FK) | Stores both buyers and sellers in a single normalized table. |
| `Cars` | `Id` (`int`, Identity), `Brand` (`nvarchar(50)`, NN), `Model` (`nvarchar(50)`, NN), `Plate` (`nvarchar(10)`), `Year` (`int`), `EngineCapacity` (`decimal(5,2)`), `Color` (`nvarchar(20)`), `Price` (`decimal(10,2)`), `IsSold` (`bit`), `AcceptDate` (`date`), `SoldDate` (`date`), `IsBrandNew` (`bit`), `SellerId` (`int`, FK), `BuyerId` (`int`, FK) | Central dealership vehicle inventory linked to buyer and seller records in `People`. |
| `Transactions` | `Id` (`int`, Identity), `CarId` (`int`, FK), `SellerId` (`int`, FK), `BuyerId` (`int`, FK), `SaleDate` (`datetime`), `SalePrice` (`decimal(18,2)`) | Records vehicle transaction entries from the `Purchase` POST action. |
| `Sales` | `Id` (`int`, Identity), `CarId` (`int`, FK), `SellerId` (`int`, FK), `BuyerId` (`int`, FK), `SaleDate` (`date`), `SalePrice` (`decimal(10,2)`) | Present in the EDMX schema with relationships to `Cars` and `People`; currently unused in controller code. |
| `Users` | `Id` (`int`, Identity), `Username` (`nvarchar(50)`, NN), `Password` (`nvarchar(50)`, NN) | Stores credentials queried during login. |

---

## Repository Structure

```text
CarGallery/
├── .gitattributes
├── .gitignore
├── OtoGaleriCCC.sln                  # Visual Studio solution file
├── README.md
└── OtoGaleriCCC/
    ├── App_Start/
    │   └── RouteConfig.cs            # Default MVC routing configuration
    ├── Content/
    │   └── Site.css                  # Base stylesheet
    ├── Controllers/
    │   └── HomeController.cs         # Main controller (auth, cars, people, transactions)
    ├── Models/
    │   ├── Deneme.edmx               # Entity Framework Database-First model (SSDL/CSDL/MSL)
    │   ├── Deneme.edmx.diagram       # EF Designer diagram layout
    │   ├── Deneme.Context.tt         # T4 template for DbContext generation
    │   ├── Deneme.Context.cs         # Generated AutoGalleryEntities2 DbContext
    │   ├── Deneme.tt                 # T4 template for POCO entity generation
    │   ├── Deneme.cs / Deneme.Designer.cs
    │   ├── Cars.cs                   # Generated entity class
    │   ├── People.cs                 # Generated entity class
    │   ├── Sales.cs                  # Generated entity class
    │   ├── State.cs                  # Generated entity class
    │   ├── Transactions.cs           # Generated entity class
    │   └── Users.cs                  # Generated entity class
    ├── Properties/
    │   └── AssemblyInfo.cs
    ├── Views/
    │   ├── _ViewStart.cshtml         # Assigns default shared layout
    │   ├── web.config                # Razor configuration and BlockViewHandler
    │   ├── Shared/
    │   │   └── _Layout.cshtml        # Shared layout, navbar, carousel, CDN assets
    │   ├── Home/                     # 16 Razor views (Index, Login, Page, Cars, People, Sales)
    │   └── images/                   # Vehicle images stored under Views/images/
    ├── Global.asax / Global.asax.cs  # Application entry point
    ├── OtoGaleriCCC.csproj           # Project file (.NET Framework 4.7.2)
    ├── packages.config               # NuGet package manifest
    ├── Web.config                    # Application settings and EF connection strings
    ├── Web.Debug.config
    └── Web.Release.config
```

---

## Installation and Configuration

### Prerequisites
- **Operating System:** Windows (required for .NET Framework 4.7.2 and IIS Express).
- **IDE:** Visual Studio (with the **ASP.NET and web development** workload installed).
- **Framework:** .NET Framework 4.7.2 Developer Pack.
- **Package Manager:** NuGet Package Restore (to restore dependencies declared in `OtoGaleriCCC/packages.config`).
- **Database Engine:** Microsoft SQL Server (Express, Developer, or LocalDB).

### Setup Steps
1. **Clone the repository:**
   ```bash
   git clone https://github.com/frk4nyilamaz/CarGallery.git
   ```
2. **Open the solution:**
   Open `OtoGaleriCCC.sln` in Visual Studio and allow NuGet to restore packages listed in `OtoGaleriCCC/packages.config`.
3. **Create the SQL Server database manually:**
   > **Important:** A SQL database creation or seed script (`.sql`) is **not** included in this repository. To run the application, create a SQL Server database named `AutoGallery` with the tables, column types, and foreign keys defined in `OtoGaleriCCC/Models/Deneme.edmx` (summarized in [Database Design](#database-design)), and populate at least:
   > - `State` rows (`Id = 1` for Buyers, `Id = 2` for Sellers)
   > - At least one user account in `Users`
4. **Update the connection string:**
   In `OtoGaleriCCC/Web.config`, replace `YOUR_SERVER_NAME\YOUR_SQL_INSTANCE` inside the `AutoGalleryEntities2` connection string with your local SQL Server instance name (using Windows Integrated Security or your preferred SQL Server authentication settings):
   ```xml
   <add name="AutoGalleryEntities2"
        connectionString="metadata=res://*/Models.Deneme.csdl|res://*/Models.Deneme.ssdl|res://*/Models.Deneme.msl;provider=System.Data.SqlClient;provider connection string=&quot;data source=YOUR_SERVER_NAME\YOUR_SQL_INSTANCE;initial catalog=AutoGallery;integrated security=True;multipleactiveresultsets=True;trustservercertificate=True;application name=EntityFramework&quot;"
        providerName="System.Data.EntityClient" />
   ```
5. **Run via IIS Express:**
   Start the project in Visual Studio using IIS Express (configured for `http://localhost:52301/` and `https://localhost:44357/`). Internet access is required for CDN-hosted Bootstrap, jQuery, Font Awesome, and Google Fonts assets.

---

## Known Limitations

Because this repository preserves the original student implementation as-is, several architectural, security, and functional limitations remain present:

- **No Database Migration or DDL Script:** The `AutoGallery` SQL Server schema must be recreated manually from `OtoGaleriCCC/Models/Deneme.edmx`.
- **Authentication & Authorization:** `Login` verifies credentials against `Users` using plaintext password comparison and does not issue an authentication cookie or session flag. Controller actions are not decorated with `[Authorize]`, and the logout link in `Page.cshtml` points directly to `Login` rather than `Logout`.
- **Purchase & Sale Form Mismatches:**
  - `Purchase.cshtml` binds field names `Id` and `Price` (and passes a `SelectList` to `Html.TextBox`), whereas `HomeController.Purchase` (POST) expects `carId` and `salePrice`, causing null checks to redirect directly to `SaleSuccess` without persisting changes.
  - `Sale` (GET) initializes `SelectList(unsoldCars, "Id", "CarID")` even though `Cars` has no `CarID` property, and `Sale.cshtml` binds `ViewBag.Cars` instead of `ViewBag.Sellers` to the seller dropdown.
- **Data Type & Schema Edge Cases:** `Cars.EngineCapacity` is `decimal(5,2)` in SQL Server but accepted as `int` / `int?` in `AddCar` and `EditCar`; `People.Gender` is `char(1)` in SQL Server while views render an unrestricted text input; `Cars.cshtml` evaluates nullable `IsSold` directly in Razor ternary expressions.
- **Layout & Static Asset Paths:** Nine Razor views include full `<!DOCTYPE html><html>...</html>` markup despite inheriting `_Layout.cshtml` via `_ViewStart.cshtml`. Several views reference missing local files (`~/Content/bootstrap.min.css`, `~/Scripts/...`, `~/images/...`), `Views/images/` is blocked from direct HTTP access by `Views/web.config` (`BlockViewHandler`), and `_Layout.cshtml` references the discontinued `source.unsplash.com` image endpoints.
- **Project File & Unused Artifacts:** `Views/Home/EditPerson.cshtml` exists on disk but is not listed in `OtoGaleriCCC.csproj`. `Views/Home/Kullanicilar.cshtml`, `Models/Sales.cs`, an unused `_context` field in `HomeController.cs`, and legacy connection strings (`AutoGalleryEntities`, `AutoGalleryEntities1`) remain in the codebase as development artifacts.
- **Monolithic Structure & Testing:** All actions live in a single `HomeController` without service/repository layers, dependency injection, `DbContext` disposal overrides, or automated test coverage.
