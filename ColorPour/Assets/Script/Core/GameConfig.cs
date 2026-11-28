using System.Collections.Generic;
using BottleFill.Core.Save;
using BottleFill.Core.Store;
using BottleFill.Data;
using BottleFill.Levels;
using BottleFill.Meta.Lab;
using BottleFill.Meta.Store;
using UnityEngine;

namespace BottleFill.Core
{
    /// <summary>
    /// Oyunun ortak ayarlari. Sahneler tek tek asset aramak yerine bunu kullanir.
    /// </summary>
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Bottle Fill/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [Header("Leveller")]
        [SerializeField] private LevelCatalog levelCatalog;
        [SerializeField] private ColorRegistry colorRegistry;
        [SerializeField] private ColorMixTable mixTable;
        [SerializeField] private ScoringConfig scoring;

        [Header("Ekonomi")]
        [Tooltip("Level kendi odulunu belirtmiyorsa ilk tamamlanista verilecek para.")]
        [Min(0)] [SerializeField] private int defaultLevelReward = 50;

        [Header("Laboratuvar")]
        [SerializeField] private LabCatalog labCatalog;

        [Header("Magaza")]
        [Tooltip("Gercek parayla satilan para paketleri, magazada bu sirayla gorunur.")]
        [SerializeField] private List<CoinPackDefinition> coinPacks = new List<CoinPackDefinition>();

        public LevelCatalog LevelCatalog => levelCatalog;
        public ColorRegistry ColorRegistry => colorRegistry;
        public ColorMixTable MixTable => mixTable;
        public ScoringConfig Scoring => scoring;
        public int DefaultLevelReward => defaultLevelReward;
        public LabCatalog LabCatalog => labCatalog;
        public IReadOnlyList<CoinPackDefinition> CoinPacks => coinPacks;

        /// <summary>Levellerin nereden gelecegine karar verilen tek yer.</summary>
        public ILevelRepository CreateLevelRepository() => new CatalogLevelRepository(levelCatalog);

        /// <summary>Oyuncu verisinin nereye kaydedilecegine karar verilen tek yer.</summary>
        public ISaveStorage CreateSaveStorage() => new FileSaveStorage();

        /// <summary>
        /// Gercek parali satin almanin nasil yapilacagina karar verilen tek yer.
        /// Yayindan once burasi Unity IAP ile calisan servisi dondurecek.
        /// </summary>
        public IPurchaseService CreatePurchaseService() => new FakePurchaseService();
    }
}
