using System.Threading.Tasks;
using UnityEngine;

namespace BottleFill.Core.Store
{
    /// <summary>
    /// Gelistirme icin sahte magaza: odeme almadan satin almayi basarili sayar.
    /// Guvenlik icin sadece editorde ve development build'de calisir; yayin surumunde her zaman basarisiz olur.
    /// </summary>
    public class FakePurchaseService : IPurchaseService
    {
        private const int SimulatedDelayMs = 600;

        public string GetPriceText(string productId, string fallback) => fallback;

        public async Task<PurchaseResult> PurchaseAsync(string productId)
        {
            if (!Application.isEditor && !Debug.isDebugBuild)
            {
                Debug.LogError("Test magazasi yayin surumunde kullanilamaz. Gercek magaza servisini bagla.");
                return PurchaseResult.Failed;
            }

            // Gercek magazadaki bekleme hissini taklit et.
            await Task.Delay(SimulatedDelayMs);
            Debug.Log($"[TEST MAGAZA] '{productId}' gercek odeme olmadan satin alindi.");
            return PurchaseResult.Success;
        }
    }
}
