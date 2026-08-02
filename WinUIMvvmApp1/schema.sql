-- Phase 0: Core registries (single-tenant)

create table item_categories (
  id uuid primary key default gen_random_uuid(),
  name text not null
);

create table warehouses (
  id uuid primary key default gen_random_uuid(),
  name text not null,
  address text,
  capacity_note text,
  reorder_threshold_pct int default 20
);

create table suppliers (
  id uuid primary key default gen_random_uuid(),
  name text not null,
  contact_number text,
  email text,
  address text,
  status text default 'active'
);

create table staff_members (
  id uuid primary key default gen_random_uuid(),
  staff_code text unique not null,
  full_name text not null,
  contact_number text,
  assigned_shift text,
  role text,
  status text default 'active'
);

create table items (
  id uuid primary key default gen_random_uuid(),
  item_code text unique not null,
  name text not null,
  category_id uuid references item_categories(id),
  unit_of_measure text not null,
  brand_model text,
  reorder_level numeric,
  unit_cost numeric,
  selling_price numeric,
  current_stock numeric default 0,
  assigned_warehouse_id uuid references warehouses(id),
  status text default 'active',
  barcode text,
  photo_url text
);

-- Row Level Security: any authenticated user can read/write for now.
-- Tighten these policies later once roles/permissions are built (Phase 4).
alter table item_categories enable row level security;
alter table warehouses enable row level security;
alter table suppliers enable row level security;
alter table staff_members enable row level security;
alter table items enable row level security;

create policy "Authenticated users can do everything on item_categories"
  on item_categories for all
  to authenticated
  using (true) with check (true);

create policy "Authenticated users can do everything on warehouses"
  on warehouses for all
  to authenticated
  using (true) with check (true);

create policy "Authenticated users can do everything on suppliers"
  on suppliers for all
  to authenticated
  using (true) with check (true);

create policy "Authenticated users can do everything on staff_members"
  on staff_members for all
  to authenticated
  using (true) with check (true);

create policy "Authenticated users can do everything on items"
  on items for all
  to authenticated
  using (true) with check (true);
