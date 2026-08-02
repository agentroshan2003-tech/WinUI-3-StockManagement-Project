# Warehouse Stock Management ERP — WinUI 3 Architecture & Build Guide
## Generalized for ALL Stock Types (Machine Parts, Construction Site Items, Mobile Shop Inventory, etc.)
## Target: WinUI 3 + MVVM in Visual Studio Community

> **What changed from the previous version:** The original report was fuel/machine-consumption specific (litres, engine hours, tanks). This version generalizes every module so it works for **any warehouse/inventory business** — spare parts, construction materials, retail/mobile shop stock, or fuel — by making "Item," "Warehouse," and "Stock Movement" the core generic concepts. Machine-fuel tracking still fits in as one *configurable* item category, not the whole system.

---

## 1. Architecture Overview (Multi-Tenant — Unchanged Core Design)

The multi-tenant model from before still applies — this part of your report wasn't fuel-specific and stays the same:

```
┌──────────────────────────────────────────────┐
│         PLATFORM MASTER DB (Supabase)         │
│  - platform_admins (Super Admin login)        │
│  - companies (name, slug, logo, contact,      │
│      supabase_url, supabase_service_key,      │
│      supabase_anon_key [encrypted], status)   │
└───────────────────┬────────────────────────────┘
                     │ WinUI 3 app reads this FIRST
                     │ to know which company DB to connect to
        ┌────────────┼────────────┐
        ▼            ▼            ▼
  ┌───────────┐ ┌───────────┐ ┌───────────┐
  │ Company A │ │ Company B │ │ Company C │
  │ (e.g. a   │ │ (e.g. a   │ │ (e.g. a   │
  │ hardware  │ │ construc- │ │ mobile    │
  │ warehouse)│ │ tion site)│ │ shop)     │
  └───────────┘ └───────────┘ └───────────┘
```

Each company chooses **which item categories/business type they operate** during onboarding (see Section 10) — the same schema and app serve a machine-parts warehouse, a construction site store, or a mobile phone shop without code changes, only configuration.

---

## 2. Project Structure (WinUI 3 + MVVM) — Generalized Naming

```
StockERP.App/
├── App.xaml / App.xaml.cs
├── MainWindow.xaml
├── Views/
│   ├── SuperAdminLoginPage.xaml
│   ├── CompanyLoginPage.xaml
│   ├── CompanySetupPage.xaml        (company onboarding + business type)
│   ├── DashboardPage.xaml           (Analytics Dashboard)
│   ├── ItemRegistryPage.xaml        (Module 1.1 — Product/Item Master)
│   ├── SupplierRegistryPage.xaml    (Module 1.2 — Suppliers/Vendors)
│   ├── StaffRegistryPage.xaml       (Module 1.3 — Stock handlers/staff, was "Stocker")
│   ├── WarehouseLocationPage.xaml   (Module 1.4 — Warehouses/Zones/Sites)
│   ├── StockEntryPage.xaml          (Module 2 — Stock In/Out Transaction Entry)
│   ├── InventoryManagementPage.xaml (Module 3 — Stock Levels & Reorder)
│   ├── AlertsPage.xaml              (Module 5)
│   ├── UserRoleManagementPage.xaml  (Module 6)
│   ├── VoucherDocumentsPage.xaml    (Module 7)
│   ├── ReportsPage.xaml             (Module: Reports, 10+ types)
│   └── SettingsPage.xaml            (Supabase config per company)
├── ViewModels/
│   ├── DashboardViewModel.cs
│   ├── ItemRegistryViewModel.cs
│   ├── StockEntryViewModel.cs
│   ├── ... (one per page, matching Views 1:1)
├── Models/
│   ├── Company.cs
│   ├── Item.cs                      (was Machine.cs — now generic product/part/SKU)
│   ├── ItemCategory.cs              (new — Machine Parts, Construction Material, Mobile/Electronics, Fuel, etc.)
│   ├── Supplier.cs
│   ├── StaffMember.cs               (was Stocker.cs)
│   ├── StockTransaction.cs          (in/out, generic quantity + unit)
│   ├── Warehouse.cs                 (was Tank.cs — generic storage location)
│   ├── Alert.cs
│   ├── User.cs (with Role enum)
│   └── Voucher.cs
├── Services/
│   ├── MasterDbService.cs
│   ├── TenantSupabaseService.cs
│   ├── AuthService.cs
│   ├── AlertEngineService.cs
│   └── ReportExportService.cs
└── Helpers/
    └── RoleAuthorizationHelper.cs
```

---

## 3. Database Schema — Generalized

### Master DB (unchanged from before)
```sql
create table platform_admins (
  id uuid primary key default gen_random_uuid(),
  email text unique not null,
  password_hash text not null,
  name text
);

create table companies (
  id uuid primary key default gen_random_uuid(),
  company_name text not null,
  slug text unique not null,
  business_type text,                    -- NEW: 'machine_parts', 'construction', 'retail_mobile_shop', 'fuel', 'general_warehouse', custom
  logo_url text,
  contact_email text,
  phone text,
  supabase_url text not null,
  supabase_service_key text not null,
  supabase_anon_key text not null,
  status text default 'active',
  connected boolean default false,
  created_at timestamp default now()
);
```

### Per-Company DB — Generalized Schema

```sql
-- Module 1.1 — Item / Product Master (replaces machine-only registry)
create table item_categories (
  id uuid primary key default gen_random_uuid(),
  name text not null                     -- e.g. "Spare Parts", "Cement & Aggregates",
);                                         --      "Mobile Accessories", "Diesel/Fuel"

create table items (
  id uuid primary key default gen_random_uuid(),
  item_code text unique not null,        -- SKU / part number (was "Machine ID")
  name text not null,                    -- e.g. "Hydraulic Pump Seal", "OPC 53 Cement",
                                          --      "USB-C Cable", "Diesel"
  category_id uuid references item_categories(id),
  unit_of_measure text not null,         -- pcs, kg, litre, bag, box, metre, etc.
  brand_model text,                      -- optional: manufacturer/brand
  reorder_level numeric,                 -- generic reorder threshold (replaces tank_capacity logic)
  unit_cost numeric,                     -- purchase cost per unit
  selling_price numeric,                 -- optional, for shops that resell
  current_stock numeric default 0,       -- running balance, updated by transactions
  assigned_warehouse_id uuid,            -- default storage location
  status text default 'active',          -- Active / Discontinued
  barcode text,                          -- optional, for retail/mobile shop scanning
  photo_url text,
  next_service_date date                 -- optional: only relevant if item IS equipment/machine
);

-- Module 1.2 — Supplier / Vendor Registry
create table suppliers (
  id uuid primary key default gen_random_uuid(),
  name text not null,
  contact_number text,
  email text,
  address text,
  status text default 'active'
);

-- Module 1.3 — Staff / Stock Handler Registry (was "Stocker Registry")
create table staff_members (
  id uuid primary key default gen_random_uuid(),
  staff_code text unique not null,
  full_name text not null,
  contact_number text,
  assigned_shift text,
  role text,                             -- links to app_users.role
  status text default 'active'
);

-- Module 1.4 — Warehouses / Sites / Zones (was tanks + zones combined, now generic)
create table warehouses (
  id uuid primary key default gen_random_uuid(),
  name text not null,                    -- e.g. "Main Warehouse", "Site Store - Block A", "Shop Floor"
  address text,
  capacity_note text,                    -- free text, since capacity varies by business type
  reorder_threshold_pct int default 20
);

-- Module 2 — Stock Transactions (generic in/out, replaces fuel-dispensing-only entry)
create table stock_transactions (
  id uuid primary key default gen_random_uuid(),
  timestamp timestamp default now(),
  item_id uuid references items(id),
  warehouse_id uuid references warehouses(id),
  staff_id uuid references staff_members(id),
  transaction_type text not null,        -- 'IN' (received/purchased) or 'OUT' (issued/sold/consumed)
  quantity numeric not null,
  unit_cost numeric,                     -- for IN transactions (purchase cost)
  reference_no text,                     -- PO number, voucher, work order, invoice no.
  linked_to text,                        -- optional: machine ID, project name, customer name — flexible tag
  photo_url text,
  remarks text,
  approved boolean default false
);

-- Module 1.2b — Purchase / Inward Entry (generalized from "Tanker Inward")
create table purchase_inward (
  id uuid primary key default gen_random_uuid(),
  warehouse_id uuid references warehouses(id),
  supplier_id uuid references suppliers(id),
  reference_no text,                     -- delivery note / invoice number
  item_id uuid references items(id),
  quantity numeric,
  unit_cost numeric,
  date date,
  invoice_url text
);

-- Module 5 — Alerts (generic thresholds instead of fuel-specific)
create table alerts (
  id uuid primary key default gen_random_uuid(),
  type text,                             -- Low Stock, Overstock, Slow-Moving, Reorder Due, etc.
  message text,
  severity text,
  related_item_id uuid references items(id),
  created_at timestamp default now(),
  resolved boolean default false
);

-- Module 6 — Users (unchanged)
create table app_users (
  id uuid primary key default gen_random_uuid(),
  full_name text,
  employee_id text,
  role text not null,                    -- Admin, Supervisor, StockHandler, Accounts, Viewer
  email text unique,
  password_hash text,
  last_login timestamp,
  status text default 'active',
  two_factor_enabled boolean default false
);

-- Module 7 — Vouchers (unchanged concept, generic reference)
create table vouchers (
  id uuid primary key default gen_random_uuid(),
  voucher_no text unique,
  transaction_id uuid references stock_transactions(id),
  reference_note text,                   -- was "work_order_no" — now generic (PO, project, sale ref)
  pdf_url text
);
```

**Key generalization:** the old `machines` table is gone — equipment/machinery is now just another **item category** if a company needs to track it (e.g., "Machine Parts" business type could still log which machine a part was issued *to*, using the flexible `linked_to` text field on transactions, without hardcoding machine-specific columns into the core schema).

---

## 4. Business-Type Examples — How the Same Schema Serves Different Warehouses

| Business Type | `item_categories` example | `items` example | `unit_of_measure` | `warehouses` example |
|---|---|---|---|---|
| **Machine Parts Store** | Hydraulics, Filters, Belts | "Hydraulic Pump Seal 40mm" | pcs | Main Store, Site Van Stock |
| **Construction Site** | Cement, Steel, Bricks | "OPC 53 Cement" | bag | Site Store A, Site Store B |
| **Mobile Shop** | Phones, Accessories, Repairs Parts | "iPhone 15 Screen" | pcs | Shop Floor, Backroom |
| **Fuel/Machine Consumption** (legacy use case) | Diesel, Petrol | "Diesel" | litre | Tank A, Tank B |

Because everything is driven by `item_categories` + `unit_of_measure` + `warehouses`, onboarding a new company just means picking/creating categories relevant to their business — no schema change needed.

---

## 5. Dynamic Multi-Tenant Supabase Service (Unchanged Logic, Generic Methods)

```csharp
public class TenantSupabaseService
{
    private HttpClient _http;

    public async Task<Company> AuthenticateAndResolveTenantAsync(string email, string password)
    {
        var masterHttp = new HttpClient { BaseAddress = new Uri(MasterDbConfig.Url) };
        masterHttp.DefaultRequestHeaders.Add("apikey", MasterDbConfig.AnonKey);

        var company = await ResolveCompanyForUserAsync(masterHttp, email);

        _http = new HttpClient { BaseAddress = new Uri(company.SupabaseUrl) };
        _http.DefaultRequestHeaders.Add("apikey", company.SupabaseAnonKey);

        return company;
    }

    public async Task<List<Item>> GetItemsAsync(string categoryFilter = null)
    {
        var query = "/rest/v1/items?select=*";
        if (!string.IsNullOrEmpty(categoryFilter))
            query += $"&category_id=eq.{categoryFilter}";

        var response = await _http.GetAsync(query);
        response.EnsureSuccessStatusCode();
        return JsonConvert.DeserializeObject<List<Item>>(await response.Content.ReadAsStringAsync());
    }

    public async Task<List<Warehouse>> GetWarehousesAsync() { /* same pattern */ return null; }
    public async Task<List<StockTransaction>> GetTransactionsAsync(DateTime from, DateTime to) { /* same pattern */ return null; }
}
```

---

## 6. Role & Permission Enforcement (Unchanged Structure, Relabeled)

```csharp
public enum UserRole { SuperAdmin, Admin, Supervisor, StockHandler, Accounts, Viewer }

public static class RoleAuthorizationHelper
{
    private static readonly Dictionary<string, UserRole[]> Permissions = new()
    {
        ["CreateDeleteAdmin"]      = new[] { UserRole.SuperAdmin },
        ["CreateOtherRoles"]       = new[] { UserRole.SuperAdmin, UserRole.Admin },
        ["EnterStockTransaction"]  = new[] { UserRole.SuperAdmin, UserRole.Admin, UserRole.Supervisor, UserRole.StockHandler },
        ["EditDeleteRecords"]      = new[] { UserRole.SuperAdmin, UserRole.Admin, UserRole.Supervisor },
        ["ApproveTransactions"]    = new[] { UserRole.SuperAdmin, UserRole.Admin, UserRole.Supervisor },
        ["ViewAllReports"]         = new[] { UserRole.SuperAdmin, UserRole.Admin, UserRole.Supervisor, UserRole.StockHandler, UserRole.Accounts, UserRole.Viewer },
        ["ExportReports"]          = new[] { UserRole.SuperAdmin, UserRole.Admin, UserRole.Supervisor, UserRole.Accounts },
        ["ManageItemMaster"]       = new[] { UserRole.SuperAdmin, UserRole.Admin, UserRole.Supervisor },
        ["ManageUsers"]            = new[] { UserRole.SuperAdmin, UserRole.Admin },
        ["ConfigureAlerts"]        = new[] { UserRole.SuperAdmin, UserRole.Admin, UserRole.Supervisor },
        ["ViewAuditLog"]           = new[] { UserRole.SuperAdmin, UserRole.Admin, UserRole.Supervisor },
        ["SetBudgets"]             = new[] { UserRole.SuperAdmin, UserRole.Admin, UserRole.Accounts },
    };

    public static bool CanPerform(string action, UserRole role) =>
        Permissions.TryGetValue(action, out var allowed) && allowed.Contains(role);
}
```

---

## 7. Dashboard Page — Generalized Panels

| Panel | Generic Meaning | WinUI 3 Control |
|---|---|---|
| Total Stock Value Today | Sum of (`current_stock` × `unit_cost`) across all items | Stat card |
| Total Stock Movement This Month | Sum of IN + OUT transaction quantities | Stat card |
| Active Items Today | Count of distinct items with a transaction today | Stat card |
| Stock by Category (Bar Chart) | Quantity/value grouped by `item_categories` | LiveCharts2 `CartesianChart` |
| Item Type Split (Pie Chart) | % breakdown by category | LiveCharts2 `PieChart` |
| Daily Movement Trend (Line Chart) | Last 30 days IN vs OUT volume | LiveCharts2 `CartesianChart` |
| Top Moving Items (Bar Chart) | Highest-quantity items by transaction volume | LiveCharts2 `CartesianChart` |
| Low Stock vs Reorder Level | Items where `current_stock` < `reorder_level` | Grouped bar or list with warning badges |
| Warehouse Stock Gauges | Fill level per warehouse (if capacity tracked) | `GaugeChart` / `ProgressRing` |
| Warehouse Heatmap | Which warehouses have most activity | Custom `ItemsControl` grid |
| Month-over-Month Comparison | Current vs previous month totals | Grouped bar chart |

Filters: Date Range • Item Category • Warehouse (replaces "Machine Category" filter).

---

## 8. Stock Entry Page — Generalized (IN and OUT, One Form)

| Field | Control | Notes |
|---|---|---|
| Date & Time | Auto-set, read-only | |
| Transaction Type | `ToggleSwitch` or Segmented control: **Stock In / Stock Out** | Replaces fixed "fill" concept |
| Item | `ComboBox` (searchable, supports barcode scan for retail) | Photo shown on selection |
| Warehouse/Location | `ComboBox` bound to Warehouses | |
| Staff/Handler | Auto-filled from logged-in user | |
| Quantity | `NumberBox`, unit label pulled from item's `unit_of_measure` | Works for pcs, kg, litre, bag, etc. |
| Unit Cost (IN only) | `NumberBox`, shown only when Type = Stock In | |
| Reference No. | `TextBox` — PO number, invoice, work order, sale receipt | Generic across business types |
| Linked To (optional) | `TextBox` — free text: machine ID, project name, customer name | Only relevant to some businesses |
| Photo Upload | `Button` → file picker | e.g. photo of delivery, damaged item, etc. |
| Remarks | Multiline `TextBox` | |

**Validation:**
```csharp
if (Quantity <= 0) { ShowError("Quantity cannot be zero."); return; }
if (TransactionType == "OUT" && Quantity > SelectedItem.CurrentStock)
    ShowWarning("Stock Out exceeds current available stock.");
if (TransactionType == "IN" && UnitCost <= 0)
    ShowError("Unit cost required for stock received.");
```

---

## 9. Alert Engine — Generalized Rules

```csharp
public class AlertEngineService
{
    public List<Alert> EvaluateAlerts(List<Item> items, List<StockTransaction> recentTx)
    {
        var alerts = new List<Alert>();

        foreach (var item in items)
            if (item.CurrentStock < item.ReorderLevel)
                alerts.Add(new Alert { Type = "Low Stock", Message = $"{item.Name} below reorder level" });

        foreach (var item in items)
        {
            var recentOut = recentTx.Where(t => t.ItemId == item.Id && t.TransactionType == "OUT")
                                     .Where(t => t.Timestamp > DateTime.Now.AddDays(-60));
            if (!recentOut.Any())
                alerts.Add(new Alert { Type = "Slow-Moving Stock", RelatedItemId = item.Id,
                    Message = $"{item.Name} has had no outgoing movement in 60 days" });
        }

        // Additional generic rules: Overstock (current_stock far above average usage),
        // Pending Approval (transaction not approved in 24h), Budget Overrun (Accounts role),
        // Missing Reference No. on high-value transactions

        return alerts;
    }
}
```

---

## 10. Company Settings / Onboarding — Now Includes Business Type Selection

```xml
<StackPanel Spacing="12" MaxWidth="500">
    <TextBox Header="Company Name" x:Name="CompanyNameBox"/>
    <TextBox Header="Registration No." x:Name="RegNoBox"/>
    <TextBox Header="Address" x:Name="AddressBox"/>

    <ComboBox Header="Business Type" x:Name="BusinessTypeCombo">
        <ComboBoxItem Content="Machine Parts / Spares Warehouse"/>
        <ComboBoxItem Content="Construction Site Store"/>
        <ComboBoxItem Content="Mobile Shop / Retail Electronics"/>
        <ComboBoxItem Content="Fuel / Consumable Stock"/>
        <ComboBoxItem Content="General Warehouse (Other)"/>
    </ComboBox>

    <TextBox Header="SUPABASE_URL" x:Name="SupabaseUrlBox"/>
    <PasswordBox Header="SUPABASE_SERVICE_KEY" x:Name="ServiceKeyBox"/>
    <PasswordBox Header="SUPABASE_ANON_KEY" x:Name="AnonKeyBox"/>

    <Button Content="Save" Click="SaveCompanyConfig_Click" Style="{StaticResource AccentButtonStyle}"/>
</StackPanel>
```

Selecting a **Business Type** can pre-populate a starter set of `item_categories` (e.g. choosing "Mobile Shop" auto-creates categories like "Phones," "Accessories," "Repair Parts") — a nice-to-have onboarding shortcut, not required for the system to function.

---

## 11. Reports Module — Generalized (10+ Reports)

- Daily Stock Movement Register (all IN/OUT for a day)
- Date-Range Stock Log (filterable by item/warehouse/staff)
- Item-wise Stock History
- Staff-wise Transaction Report (accountability)
- Category-wise Consumption/Sales Summary
- Warehouse-wise Stock Report
- Low Stock / Reorder Report
- Slow-Moving / Dead Stock Report
- Monthly Stock Valuation (Opening + In − Out = Closing, valued at unit cost)
- Purchase/Inward Register (from suppliers)
- Stock Reconciliation Report (system vs physical count)

Same generic `ReportDefinition` + `ReportViewModel` pattern as before — one engine, many report configs.

---

## 12. Build Order (Milestones)

1. Master DB schema + Super Admin login screen
2. Company onboarding (with Business Type) → writes to Master DB
3. `TenantSupabaseService` dynamic connection logic
4. Per-company generalized schema deployed to a test Supabase project
5. Module 1 — Item, Category, Supplier, Staff, Warehouse registries (CRUD pages)
6. Module 2 — Stock Entry page (IN/OUT) + validation rules
7. Module 3 — Inventory levels + reorder logic
8. Module 4 — Dashboard with all panels/charts
9. Module 5 — Alert engine + notifications
10. Module 6 — User/role management + permission enforcement
11. Module 7 — Voucher generation + PDF printing
12. Reports module (generic report runner)
13. Package as MSIX installer

---

## 13. Step-by-Step: Using Claude Code (CLI) Inside Visual Studio Community

*(Same workflow as before — included here for completeness since the schema changed underneath it.)*

### Step 13.1 — Install Claude Code
```
npm install -g @anthropic-ai/claude-code
```

### Step 13.2 — Open your WinUI 3 solution folder
```
cd C:\Projects\StockERP.App
claude
```

### Step 13.3 — Give it the generalized architecture as context
```
Set up a WinUI 3 solution with this folder structure: [paste Section 2 structure].
Use CommunityToolkit.Mvvm for MVVM. Target .NET 8.
This is a GENERIC warehouse stock system (not machine/fuel specific) — items can be
spare parts, construction materials, or retail products, tracked by category and warehouse.
```

### Step 13.4 — Scaffold incrementally
```
Create the Models folder with Item.cs, ItemCategory.cs, Warehouse.cs, Supplier.cs,
StaffMember.cs based on this schema: [paste Section 3 SQL]
```
```
Create MasterDbService.cs and TenantSupabaseService.cs with the dynamic
multi-tenant connection pattern: [paste Section 5]
```

### Step 13.5 — Let Claude Code build and self-correct
```
Run dotnet build and fix any compilation errors.
```

### Step 13.6 — Work module by module
```
Implement the generic Stock Entry page (IN/OUT toggle) with these fields and
validation rules: [paste Section 8]
```

### Step 13.7 — Visual review in VS Community's XAML designer after each page

### Step 13.8 — Commit checkpoints
```
git add . && git commit -m "Module 2: Generic Stock Entry (IN/OUT) complete"
```

### Step 13.9 — Package the final MSIX
```
Right-click StockERP.App → Publish → Create App Package (MSIX)
```

---

## 14. Theme & Styling — Modern UI Design Prompt

Use this prompt with Claude Code (after the project structure is scaffolded, per Section 13) to generate a consistent theme across every page, rather than styling each page ad hoc.

```
Design a modern, professional theme for a WinUI 3 warehouse stock management app.

COLOR PALETTE (define as WinUI 3 resource dictionary brushes):
- Primary Background: #0F1B3C (deep navy blue) — main app background, sidebar
- Secondary Background: #1A2B5C (medium blue) — cards, panels, elevated surfaces
- Page Background: #F4F6FB (soft off-white) — main content area behind cards
- Primary Text: #FFFFFF (white) — text on dark/blue surfaces
- Secondary Text: #0F1B3C (dark navy) — text on light surfaces
- Muted Text: #9AA5C7 (soft blue-gray) — captions, placeholders, disabled states
- Accent/Action: #2D6CDF (bright blue) — primary buttons, links, active nav item
- Success: #2ECC71 (green) — in-stock, approved, positive status
- Warning: #F5A623 (amber) — low stock, pending, needs attention
- Danger: #E74C3C (red) — out-of-stock, alerts, delete actions, overdue
- Border/Divider: #2A3B6C (subtle blue-gray) — card borders, dividers on dark surfaces

TYPOGRAPHY:
- Headings: Segoe UI Semibold, sizes 28/22/18 for Page Title / Section / Subsection
- Body: Segoe UI Regular, 14px
- Data/Numbers (DataGrid, stat cards): Segoe UI, tabular figures, 14-16px
- Captions/labels: Segoe UI, 12px, Muted Text color

LAYOUT CONCEPT:
- Left sidebar (fixed 240px): Primary Background navy, white nav items, active item
  highlighted with Accent color left-border + slightly lighter background
- Top bar: Page Background, breadcrumb/title left, search + user avatar right
- Main content: Page Background, content in white Cards with 12px corner radius,
  8px shadow elevation, 24px internal padding
- Stat cards on Dashboard: dark navy background, white numbers, colored trend
  indicator (green up / red down)

COMPONENT STYLING:
- Buttons: Accent blue background, white text, 8px corner radius, no border;
  Danger actions (delete) use Danger red instead
- Status badges (Low Stock / In Stock / Out of Stock): pill-shaped, 12px corner
  radius, colored background (Danger/Success/Warning) with white text
- DataGrid: white background, navy header row with white text, subtle row
  hover in light blue, alternating row tint #F9FAFC
- Input fields: white background, thin border in Border/Divider color, Accent
  blue border on focus
- Alerts panel: Danger red left-border accent on card, light red tint background

Apply this consistently across Dashboard, Item Registry, Stock Entry, Reports,
and Settings pages. Define all colors as named brushes in App.xaml so they can
be swapped for a dark-mode variant later without touching individual pages.
```

**Where this fits in the build order:** run this right after Step 13.3 (initial scaffold) and before building individual module pages (Step 13.6 onward) — that way every subsequent page Claude Code generates already uses the correct brushes instead of default WinUI colors that need retrofitting later.

---

## 15. Open Items to Confirm

- **Barcode scanning**: mentioned as relevant for a mobile shop — confirm if you want USB barcode scanner support (treated as keyboard input, straightforward) or camera-based scanning (more setup, needs a barcode library).
- **Selling price / POS-like features**: added `selling_price` to the item schema since a mobile shop may resell stock, not just consume it internally — confirm if you need actual point-of-sale (invoicing/billing customers) or just inventory tracking.
- **Photo/document storage, PDF library, charting library**: same assumptions as before (Supabase Storage, QuestPDF, LiveCharts2) — still apply here.
