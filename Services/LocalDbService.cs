// using SQLite;
// using MchsMauiApp.Models;

// namespace MchsMauiApp.Services;

// public class LocalDbService
// {
//     private SQLiteAsyncConnection _database;

//     public async Task InitAsync()
//     {
//         if (_database != null) return;
        
//         var dbPath = Path.Combine(FileSystem.AppDataDirectory, "mchs_offline.db3");
//         _database = new SQLiteAsyncConnection(dbPath);
//         await _database.CreateTableAsync<EmergencyCall>();
//     }

//     public async Task<List<EmergencyCall>> GetCallsAsync()
//     {
//         await InitAsync();
//         return await _database.Table<EmergencyCall>().OrderByDescending(x => x.CallTime).ToListAsync();
//     }

//     public async Task<int> SaveCallAsync(EmergencyCall call)
//     {
//         await InitAsync();
//         if (call.Id != 0)
//             return await _database.UpdateAsync(call);
//         else
//             return await _database.InsertAsync(call);
//     }

//     public async Task<int> DeleteCallAsync(EmergencyCall call)
//     {
//         await InitAsync();
//         return await _database.DeleteAsync(call);
//     }

//     // Получить записи, которые ждут отправки на сервер
//     public async Task<List<EmergencyCall>> GetUnsyncedCallsAsync()
//     {
//         await InitAsync();
//         return await _database.Table<EmergencyCall>().Where(x => !x.IsSynced).ToListAsync();
//     }
// }