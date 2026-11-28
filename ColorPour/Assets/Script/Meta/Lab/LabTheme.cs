using System.Collections.Generic;
using UnityEngine;

namespace BottleFill.Meta.Lab
{
    /// <summary>
    /// Bir alan (laboratuvar): gorunumu (oda prefab'i), item'lari ve alan listesinde gorunen bilgileri.
    /// Tum item'lari alininca oyuncu bir sonraki alana gecer.
    /// </summary>
    [CreateAssetMenu(fileName = "Theme_", menuName = "Bottle Fill/Lab/Lab Theme")]
    public class LabTheme : ScriptableObject
    {
        [SerializeField] private string displayName;

        [Tooltip("Bu laboratuvarin gorunumu: oda, raflar, masa ve icindeki LabItemView'lar.")]
        [SerializeField] private GameObject roomPrefab;

        [Tooltip("Bu laboratuvarin item'lari. Satin alma panelinde bu sirayla gorunur.")]
        [SerializeField] private List<LabUpgradeDefinition> upgrades = new List<LabUpgradeDefinition>();

        [Header("Alan listesi")]
        [Tooltip("Alan kartinda gosterilecek level araligi, orn. 1 - 100. Sadece bilgi icin.")]
        [Min(1)] [SerializeField] private int firstLevel = 1;
        [Min(1)] [SerializeField] private int lastLevel = 100;

        [Tooltip("Istege bagli: alan kartinda gosterilecek kucuk resim (tamamlanmis odanin goruntusu).")]
        [SerializeField] private Sprite preview;

        public string DisplayName => displayName;
        public GameObject RoomPrefab => roomPrefab;
        public IReadOnlyList<LabUpgradeDefinition> Upgrades => upgrades;
        public int FirstLevel => firstLevel;
        public int LastLevel => lastLevel;
        public Sprite Preview => preview;
    }
}
