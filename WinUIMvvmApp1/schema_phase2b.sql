-- Phase 2b: Allow editing/deleting stock transactions while keeping
-- items.current_stock correct. Replaces the INSERT-only trigger from
-- schema_phase2.sql with one that also reacts to UPDATE and DELETE.

create or replace function apply_stock_transaction()
returns trigger as $$
begin
  -- Reverse the OLD row's effect (on UPDATE or DELETE)
  if (TG_OP = 'UPDATE' or TG_OP = 'DELETE') then
    if old.transaction_type = 'IN' then
      update items set current_stock = current_stock - old.quantity where id = old.item_id;
    elsif old.transaction_type = 'OUT' then
      update items set current_stock = current_stock + old.quantity where id = old.item_id;
    end if;
  end if;

  -- Apply the NEW row's effect (on INSERT or UPDATE)
  if (TG_OP = 'INSERT' or TG_OP = 'UPDATE') then
    if new.transaction_type = 'IN' then
      update items set current_stock = current_stock + new.quantity where id = new.item_id;
    elsif new.transaction_type = 'OUT' then
      update items set current_stock = current_stock - new.quantity where id = new.item_id;
    end if;
  end if;

  if (TG_OP = 'DELETE') then
    return old;
  end if;
  return new;
end;
$$ language plpgsql security definer;

drop trigger if exists trg_apply_stock_transaction on stock_transactions;

create trigger trg_apply_stock_transaction
  after insert or update or delete on stock_transactions
  for each row execute function apply_stock_transaction();
