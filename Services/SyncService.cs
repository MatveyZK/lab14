// using MchsMauiApp.Models;
// using System.Collections.ObjectModel;

// namespace MchsMauiApp.Services;

// public class SyncService
// {
//     private readonly ApiService _api;
//     private readonly LocalDbService _localDb;

//     public SyncService(ApiService api, LocalDbService localDb)
//     {
//         _api = api;
//         _localDb = localDb;
//     }

//     // 1. ЗАГРУЗКА ДАННЫХ (Чтение)
//     public async Task<ObservableCollection<EmergencyCall>> GetCallsAsync()
//     {
//         try
//         {
//             // Пытаемся получить данные с сервера
//             var remoteCalls = await _api.GetCallsAsync();
            
//             // Если сервер ответил, мы очищаем локальную БД и заливаем свежие данные (синхронизация)
//             // В реальных проектах делают умное слияние (Merge), но для лабы сойдет и так:
//             var localCalls = await _localDb.GetCallsAsync();
//             foreach (var lc in localCalls)
//             {
//                 await _localDb.DeleteCallAsync(lc); // Очистка кэша
//             }

//             foreach (var rc in remoteCalls)
//             {
//                 rc.IsSynced = true;
//                 await _localDb.SaveCallAsync(rc); // Сохраняем в SQLite
//             }
            
//             return new ObservableCollection<EmergencyCall>(remoteCalls);
//         }
//         catch (Exception)
//         {
//             // Если сервер недоступен (нет интернета), берем данные из SQLite
//             var localCalls = await _localDb.GetCallsAsync();
//             return new ObservableCollection<EmergencyCall>(localCalls);
//         }
//     }

//     // 2. ДОБАВЛЕНИЕ
//     public async Task<bool> AddCallAsync(EmergencyCall call)
// {
//     call.IsSynced = false;
//     call.CallTime = DateTime.Now;

//     try
//     {
//         // 1. Пытаемся сохранить ЛОКАЛЬНО (в SQLite)
//         await _localDb.SaveCallAsync(call);
//         System.Diagnostics.Debug.WriteLine("Локально сохранено успешно.");
//     }
//     catch (Exception ex)
//     {
//         // Если упало здесь — значит проблема с SQLite (например, нет прав на запись файла)
//         System.Diagnostics.Debug.WriteLine($"ОШИБКА SQLITE: {ex.Message}");
//         // Пробрасываем ошибку дальше, чтобы интерфейс её показал
//         throw new Exception($"Ошибка локальной БД: {ex.Message}");
//     }

//     // 2. Пытаемся отправить на сервер (если он выключен, приложение не должно падать)
//     try
//     {
//         var serverCall = await _api.AddCallAsync(call);
//         if (serverCall != null)
//         {
//             call.ServerId = serverCall.Id;
//             call.IsSynced = true;
//             await _localDb.SaveCallAsync(call); // Обновляем локальную запись
//             System.Diagnostics.Debug.WriteLine("Синхронизировано с сервером.");
//         }
//     }
//     catch (Exception ex)
//     {
//         // Ошибку сети мы НЕ пробрасываем, чтобы приложение работало офлайн
//         System.Diagnostics.Debug.WriteLine($"ОШИБКА СЕТИ (офлайн): {ex.Message}");
//     }

//     return true;
// }

//     // 3. СИНХРОНИЗАЦИЯ ОФЛАЙН-ЗАПИСЕЙ
//     public async Task SyncPendingDataAsync()
//     {
//         var unsynced = await _localDb.GetUnsyncedCallsAsync();
//         foreach (var call in unsynced)
//         {
//             try
//             {
//                 if (call.ServerId == null)
//                 {
//                     // Если ServerId нет, значит это новая запись (делаем POST)
//                     var serverCall = await _api.AddCallAsync(call);
//                     if (serverCall != null)
//                     {
//                         call.ServerId = serverCall.Id;
//                         call.IsSynced = true;
//                         await _localDb.SaveCallAsync(call);
//                     }
//                 }
//                 else
//                 {
//                     // Если ServerId есть, значит запись обновляли (делаем PUT)
//                     bool success = await _api.UpdateCallAsync(call);
//                     if (success)
//                     {
//                         call.IsSynced = true;
//                         await _localDb.SaveCallAsync(call);
//                     }
//                 }
//             }
//             catch { /* Пропускаем, если сервер недоступен */ }
//         }
//     }
// }