-- Phase 2: Stock Transactions (IN/OUT) with auto stock-level updates

create table stock_transactions (
  id uuid primary key default gen_random_uuid(),
  "timestamp" timestamp default now(),
  item_id uuid references items(id) not null,
  warehouse_id uuid references warehouses(id),
  staff_id uuid references staff_members(id),
  transaction_type text not null check (transaction_type in ('IN', 'OUT')),
  quantity numeric not null check (quantity > 0),
  unit_cost numeric,
  reference_no text,
  linked_to text,
  remarks text,
  approved boolean default true
);

alter table stock_transactions enable row level security;

create policy "Authenticated users can do everything on stock_transactions"
  on stock_transactions for all
  to authenticated
  using (true) with check (true);

-- Keep items.current_stock in sync automatically whenever a transaction is inserted.
create or replace function apply_stock_transaction()
returns trigger as $$
begin
  if new.transaction_type = 'IN' then
    update items set current_stock = current_stock + new.quantity where id = new.item_id;
  elsif new.transaction_type = 'OUT' then
    update items set current_stock = current_stock - new.quantity where id = new.item_id;
  end if;
  return new;
end;
$$ language plpgsql security definer;

create trigger trg_apply_stock_transaction
  after insert on stock_transactions
  for each row execute function apply_stock_transaction();
