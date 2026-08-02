using WinUIMvvmApp1.Models;

namespace WinUIMvvmApp1.Services
{
    public class SupabaseService
    {
        private readonly Supabase.Client _client;

        public SupabaseService(AuthService auth)
        {
            _client = auth.Client;
        }

        public async Task<List<Item>> GetItemsAsync()
        {
            var response = await _client.From<Item>().Get();
            return response.Models;
        }

        public async Task<Item> AddItemAsync(Item item)
        {
            var response = await _client.From<Item>().Insert(item);
            return response.Models[0];
        }

        public async Task<Item> UpdateItemAsync(Item item)
        {
            var response = await _client.From<Item>().Update(item);
            return response.Models[0];
        }

        public async Task DeleteItemAsync(Guid id)
        {
            await _client.From<Item>().Where(i => i.Id == id).Delete();
        }

        public async Task<List<ItemCategory>> GetCategoriesAsync()
        {
            var response = await _client.From<ItemCategory>().Get();
            return response.Models;
        }

        public async Task<ItemCategory> AddCategoryAsync(ItemCategory category)
        {
            var response = await _client.From<ItemCategory>().Insert(category);
            return response.Models[0];
        }

        public async Task<ItemCategory> UpdateCategoryAsync(ItemCategory category)
        {
            var response = await _client.From<ItemCategory>().Update(category);
            return response.Models[0];
        }

        public async Task DeleteCategoryAsync(Guid id)
        {
            await _client.From<ItemCategory>().Where(c => c.Id == id).Delete();
        }

        public async Task<List<Warehouse>> GetWarehousesAsync()
        {
            var response = await _client.From<Warehouse>().Get();
            return response.Models;
        }

        public async Task<Warehouse> AddWarehouseAsync(Warehouse warehouse)
        {
            var response = await _client.From<Warehouse>().Insert(warehouse);
            return response.Models[0];
        }

        public async Task<Warehouse> UpdateWarehouseAsync(Warehouse warehouse)
        {
            var response = await _client.From<Warehouse>().Update(warehouse);
            return response.Models[0];
        }

        public async Task DeleteWarehouseAsync(Guid id)
        {
            await _client.From<Warehouse>().Where(w => w.Id == id).Delete();
        }

        public async Task<List<Supplier>> GetSuppliersAsync()
        {
            var response = await _client.From<Supplier>().Get();
            return response.Models;
        }

        public async Task<Supplier> AddSupplierAsync(Supplier supplier)
        {
            var response = await _client.From<Supplier>().Insert(supplier);
            return response.Models[0];
        }

        public async Task<Supplier> UpdateSupplierAsync(Supplier supplier)
        {
            var response = await _client.From<Supplier>().Update(supplier);
            return response.Models[0];
        }

        public async Task DeleteSupplierAsync(Guid id)
        {
            await _client.From<Supplier>().Where(s => s.Id == id).Delete();
        }

        public async Task<List<StaffMember>> GetStaffMembersAsync()
        {
            var response = await _client.From<StaffMember>().Get();
            return response.Models;
        }

        public async Task<StaffMember> AddStaffMemberAsync(StaffMember staff)
        {
            var response = await _client.From<StaffMember>().Insert(staff);
            return response.Models[0];
        }

        public async Task<StaffMember> UpdateStaffMemberAsync(StaffMember staff)
        {
            var response = await _client.From<StaffMember>().Update(staff);
            return response.Models[0];
        }

        public async Task DeleteStaffMemberAsync(Guid id)
        {
            await _client.From<StaffMember>().Where(s => s.Id == id).Delete();
        }

        public async Task<List<StockTransaction>> GetRecentStockTransactionsAsync(int limit = 50)
        {
            var response = await _client.From<StockTransaction>()
                .Order(t => t.Timestamp, Supabase.Postgrest.Constants.Ordering.Descending)
                .Limit(limit)
                .Get();
            return response.Models;
        }

        public async Task<StockTransaction> AddStockTransactionAsync(StockTransaction transaction)
        {
            var response = await _client.From<StockTransaction>().Insert(transaction);
            return response.Models[0];
        }

        public async Task<List<StockTransaction>> GetStockTransactionsSinceAsync(DateTime sinceUtc)
        {
            var response = await _client.From<StockTransaction>()
                .Filter(t => t.Timestamp, Supabase.Postgrest.Constants.Operator.GreaterThanOrEqual, sinceUtc)
                .Order(t => t.Timestamp, Supabase.Postgrest.Constants.Ordering.Ascending)
                .Get();
            return response.Models;
        }

        public async Task<StockTransaction> UpdateStockTransactionAsync(StockTransaction transaction)
        {
            var response = await _client.From<StockTransaction>().Update(transaction);
            return response.Models[0];
        }

        public async Task DeleteStockTransactionAsync(Guid id)
        {
            await _client.From<StockTransaction>().Where(t => t.Id == id).Delete();
        }

        public async Task<bool> CheckConnectionAsync()
        {
            try
            {
                await _client.From<ItemCategory>().Limit(1).Get();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}