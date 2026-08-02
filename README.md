# 🏗️ Construction Stock Management

A WinUI 3 desktop application for tracking warehouse and construction-site inventory — products, categories, suppliers, warehouses, users, and stock movements — backed by a cloud [Supabase](https://supabase.com) (PostgreSQL) database.

Built with **.NET 10 + WinUI 3**, using the MVVM pattern and [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet).

---

## ✨ Features

### Authentication
- Sign in / sign up via **Supabase Auth** (email + password)
- Session persisted locally — no need to log in on every launch
- Logout from the account menu

### Dashboard
- Live stat cards: Total Items, In Stock, Low Stock, Out of Stock
- **Stock by Category** pie chart
- **Daily Movement Trend** (Stock In vs. Stock Out) line chart, last 30 days
- "Items Needing Reorder" list, auto-flagged from reorder levels

### Inventory Registries (full CRUD)
- **Products** — SKU, name, category, unit of measure, unit cost, reorder level, current stock
- **Categories**
- **Suppliers**
- **Warehouses** — name, address, capacity note, reorder threshold %
- **Users** — staff code, full name, contact, shift, role, active status

### Stock Entry (Purchase / Sale style)
- **Stock In** and **Stock Out** as separate guided flows
- Multi-item cart — add several products to one voucher, each with its own quantity and unit cost, before saving
- Live stock validation (Stock Out can't exceed available quantity)
- **Save** or **Save & Print** — printing opens the native Windows print dialog with a company-branded, half-A4 itemized voucher (auto-filled from the transaction)
- Full transaction history with inline **Edit** / **Delete** (stock levels re-adjust automatically via a database trigger)

### Settings
- **Company Profile** — name, city, business type (shown in the top bar)
- **Admin Profile** — admin name & email
- **Database** — enter/verify/save your own Supabase Project URL + Anon Key, with a live **Check Connection** button
- **Language**, **About Us**, **Privacy Policy** panels

### Top Bar
- Company name + city, centered
- Live **database connection indicator** (green = connected, red = offline)

### Account Menu
- Drop-up flyout from the sidebar: signed-in email, Language, Get Help, Subscription, Log Out

---

## 🖥️ Tech Stack

| Layer | Technology |
|---|---|
| UI Framework | WinUI 3 (Windows App SDK) |
| Runtime | .NET 10 |
| MVVM | CommunityToolkit.Mvvm |
| Backend / Database | Supabase (PostgreSQL + Auth + REST) |
| Supabase Client | [supabase-csharp](https://github.com/supabase-community/supabase-csharp) |
| Charts | [LiveCharts2](https://livecharts.dev/) (SkiaSharpView.WinUI) |
| Printing | `Microsoft.UI.Xaml.Printing` (native Windows print pipeline) |

---

## 📦 Prerequisites

- **Windows 11** (or Windows 10 1809+)
- [**.NET 10 SDK**](https://dotnet.microsoft.com/download) (preview, as used during development)
- **Visual Studio 2022** (17.8+) with the *Windows App SDK* / *.NET Desktop Development* workload, **or** the .NET CLI
- A free **[Supabase](https://supabase.com)** account and project

---

## 🚀 Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/agentroshan2003-tech/WinUI-3-StockManagement-Project.git
cd WinUI-3-StockManagement-Project
```

### 2. Create your Supabase project

1. Go to [supabase.com](https://supabase.com) → **New Project**
2. Once created, open the **SQL Editor** and run the schema files **in order**, found in `WinUIMvvmApp1/`:
   - [`schema.sql`](WinUIMvvmApp1/schema.sql) — core tables: `item_categories`, `warehouses`, `suppliers`, `staff_members`, `items` (with Row Level Security enabled)
   - [`schema_phase2.sql`](WinUIMvvmApp1/schema_phase2.sql) — `stock_transactions` table + trigger that auto-updates item stock levels on insert
   - [`schema_phase2b.sql`](WinUIMvvmApp1/schema_phase2b.sql) — upgrades the trigger to also handle transaction edits/deletes correctly
3. Go to **Authentication → Providers → Email** and **disable "Confirm email"** for easier local testing (re-enable before shipping to real users)
4. Go to **Project Settings → API** and copy your **Project URL** and **anon public key**

### 3. Configure the app

```bash
cd WinUIMvvmApp1
cp appsettings.example.json appsettings.json
```

Edit `appsettings.json` with your Supabase credentials:

```json
{
  "Supabase": {
    "Url": "https://YOUR-PROJECT-REF.supabase.co",
    "AnonKey": "YOUR-ANON-PUBLIC-KEY"
  }
}
```

> `appsettings.json` is gitignored — your credentials never get committed. You can also enter/update these later from **Settings → Database** inside the running app.

### 4. Build & run

```bash
dotnet build
dotnet run --project WinUIMvvmApp1
```

Or open `WinUIMvvmApp1.slnx` in Visual Studio and press **F5**.

### 5. First launch

- The app opens to the **Sign In** screen. Click **Sign Up** to create your first account.
- Once signed in, you'll land on the Dashboard — add a Category, Warehouse, and a Product to start populating the app.

---

## 📥 Installing a Pre-built Release (MSIX)

If you've received a packaged `.msix` build instead of building from source:

1. **Trust the certificate first** — double-click the accompanying `.cer` file → **Install Certificate** → **Local Machine** → place it in the **Trusted People** store.
2. **Install the app** — double-click the `.msix` file → **Install**.

> Windows will block installation if the certificate isn't trusted first — this is expected for self-signed/sideloaded apps outside the Microsoft Store.

### Building your own MSIX package

```bash
cd WinUIMvvmApp1
dotnet publish -c Release -r win-x64 -p:PublishProfile=win-x64 `
  -p:GenerateAppxPackageOnBuild=true `
  -p:AppxPackageSigningEnabled=true `
  -p:PackageCertificateKeyFile=YourCertificate.pfx `
  -p:PackageCertificatePassword=YourPassword
```

The signed package is written to `WinUIMvvmApp1/AppPackages/`.

---

## 📁 Project Structure

```
WinUIMvvmApp1.slnx
├── schema.sql / schema_phase2.sql / schema_phase2b.sql   # Supabase SQL, run in order
└── WinUIMvvmApp1/
    ├── App.xaml(.cs)              # App entry point, service registration
    ├── MainWindow.xaml(.cs)       # Top-level window
    ├── MainPage.xaml(.cs)         # Sidebar nav + top bar shell
    ├── LoginPage.xaml(.cs)        # Sign in / sign up
    ├── Models/                    # Item, ItemCategory, Warehouse, Supplier,
    │                               # StaffMember, StockTransaction
    ├── Services/
    │   ├── AppConfig.cs              # Reads appsettings.json (+ saved override)
    │   ├── AuthService.cs            # Supabase Auth wrapper + session persistence
    │   ├── SupabaseService.cs        # All CRUD/query calls to the database
    │   ├── CompanySettingsService.cs # Company/Admin profile local storage
    │   ├── ConnectionSettingsService.cs # Saved DB connection override
    │   ├── ConnectionTester.cs       # "Check Connection" live test
    │   └── PrintService.cs           # Native Windows print pipeline
    └── Pages/
        ├── DashboardPage.xaml(.cs)
        ├── ProductsPage.xaml(.cs) + AddProductDialog
        ├── CategoriesPage.xaml(.cs) + CategoryDialog
        ├── SuppliersPage.xaml(.cs) + SupplierDialog
        ├── WarehousesPage.xaml(.cs) + WarehouseDialog
        ├── StaffPage.xaml(.cs) + StaffDialog        (shown as "Users" in the app)
        ├── StockEntryPage.xaml(.cs)
        ├── StockTransactionDialog.xaml(.cs)          # Stock In/Out multi-item entry
        ├── TransactionEditDialog.xaml(.cs)           # Edit an existing transaction
        ├── StockVoucherControl.xaml(.cs)             # Printable voucher layout
        └── SettingsPage.xaml(.cs)                    # Company/Admin/DB/About/Privacy
```

---

## 🗄️ Database Schema Overview

| Table | Purpose |
|---|---|
| `item_categories` | Product categories |
| `warehouses` | Storage locations/sites |
| `suppliers` | Vendors |
| `staff_members` | Users / stock handlers |
| `items` | Products — SKU, cost, reorder level, live `current_stock` |
| `stock_transactions` | Every Stock In/Out movement; a trigger keeps `items.current_stock` in sync automatically (including on edit/delete) |

All tables have Row Level Security enabled with a policy allowing any authenticated user full access — see the schema files for tightening this further (e.g. per-role policies) if needed.

---

## 🔒 Security Notes

- Only the **anon public key** is ever embedded in the app — never the Supabase `service_role` key.
- Row Level Security (RLS) is enabled on every table; the client can only do what its policies allow.
- Local secrets (`appsettings.json`, `*.pfx` signing certificates) are excluded via `.gitignore` and must be provided per-environment.

---

## 👤 Developer

Developed with ❤️ by **Roshan Lal**
