using System.Threading.Tasks;
using BottleFill.Core.Store;

namespace BottleFill.Meta.Store
{
    /// <summary>
    /// Para paketi satisinin kurali: once odeme, basariliysa para cuzdana.
    /// Odemenin nasil yapildigini bilmez; IPurchaseService'e birakir.
    /// </summary>
    public class CoinShop
    {
        private readonly IPurchaseService purchases;
        private readonly Wallet wallet;

        public bool IsBusy { get; private set; }

        public CoinShop(IPurchaseService purchases, Wallet wallet)
        {
            this.purchases = purchases;
            this.wallet = wallet;
        }

        public string GetPriceText(CoinPackDefinition pack) =>
            purchases.GetPriceText(pack.ProductId, pack.FallbackPriceText);

        public async Task<PurchaseResult> BuyAsync(CoinPackDefinition pack)
        {
            // Ayni anda iki odeme baslatilmasin.
            if (IsBusy) return PurchaseResult.Failed;

            IsBusy = true;
            try
            {
                var result = await purchases.PurchaseAsync(pack.ProductId);
                if (result == PurchaseResult.Success) wallet.Add(pack.Coins);
                return result;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
