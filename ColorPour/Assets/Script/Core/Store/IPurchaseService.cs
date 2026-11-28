using System.Threading.Tasks;

namespace BottleFill.Core.Store
{
    public enum PurchaseResult
    {
        Success,    // Odeme tamamlandi
        Cancelled,  // Oyuncu vazgecti
        Failed      // Bir hata oldu
    }

    /// <summary>
    /// Gercek parayla satin almanin nasil yapildigini gizler.
    /// Simdilik test magazasi; yayinda Unity IAP ile calisan bir versiyon gelecek.
    /// Magaza ekrani hangisinin kullanildigini bilmez.
    /// </summary>
    public interface IPurchaseService
    {
        /// <summary>Magazanin oyuncuya gosterdigi yerel fiyat (orn. "29,99 TL"). Bilinmiyorsa fallback doner.</summary>
        string GetPriceText(string productId, string fallback);

        Task<PurchaseResult> PurchaseAsync(string productId);
    }
}
