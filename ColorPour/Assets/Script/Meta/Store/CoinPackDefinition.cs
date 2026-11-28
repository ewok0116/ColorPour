using UnityEngine;

namespace BottleFill.Meta.Store
{
    /// <summary>Gercek parayla satilan bir para paketi.</summary>
    [CreateAssetMenu(fileName = "Pack_", menuName = "Bottle Fill/Store/Coin Pack")]
    public class CoinPackDefinition : ScriptableObject
    {
        [Tooltip("Google Play / App Store'da tanimlanacak urun kimligi, orn. colorpour.coins_small. Sonradan degistirme.")]
        [SerializeField] private string productId;
        [SerializeField] private string displayName;
        [Min(1)] [SerializeField] private int coins = 500;
        [SerializeField] private Sprite icon;

        [Tooltip("Magazadan fiyat alinamazsa gosterilecek metin, orn. 29,99 TL")]
        [SerializeField] private string fallbackPriceText;

        public string ProductId => productId;
        public string DisplayName => displayName;
        public int Coins => coins;
        public Sprite Icon => icon;
        public string FallbackPriceText => fallbackPriceText;
    }
}
