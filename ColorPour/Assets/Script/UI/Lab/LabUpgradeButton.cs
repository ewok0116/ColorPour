using System;
using System.Text;
using BottleFill.Meta.Lab;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BottleFill.UI.Lab
{
    /// <summary>Satin alma panelinde tek bir esyanin karti.</summary>
    [RequireComponent(typeof(Button))]
    public class LabUpgradeButton : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text priceText;

        [Tooltip("Istege bagli: esyanin acilma sartlarini gosteren yazi.")]
        [SerializeField] private TMP_Text restrictionsText;

        [Header("Renkler")]
        [SerializeField] private Color metColor = new Color(0.30f, 0.69f, 0.31f);
        [SerializeField] private Color unmetColor = new Color(0.90f, 0.22f, 0.21f);
        [SerializeField] private Color priceColor = Color.black;

        private Button button;

        public LabUpgradeDefinition Upgrade { get; private set; }

        public void Setup(LabUpgradeDefinition upgrade, Action<LabUpgradeDefinition> onClick)
        {
            Upgrade = upgrade;
            button = GetComponent<Button>();

            nameText.text = upgrade.DisplayName;
            if (icon != null)
            {
                icon.sprite = upgrade.Icon;
                icon.enabled = upgrade.Icon != null;
            }

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClick(upgrade));
        }

        public void Refresh(PurchaseStatus status, PurchaseRequirements requirements)
        {
            button.interactable = status == PurchaseStatus.Available;
            bool owned = status == PurchaseStatus.Owned;

            // Fiyat: alindiysa "Alindi", degilse hep fiyat; para yetmiyorsa kirmizi.
            priceText.text = owned ? "Alindi" : Upgrade.Cost.ToString();
            priceText.color = !owned && !requirements.CanAfford ? unmetColor : priceColor;

            if (restrictionsText == null) return;

            // Alinmis esyada sartlari gostermeye gerek yok.
            if (owned)
            {
                restrictionsText.text = "";
                return;
            }

            var sb = new StringBuilder();

            if (Upgrade.UnlockAfterLevel > 0)
                AppendLine(sb, $"Level {Upgrade.UnlockAfterLevel} tamamlanmali", requirements.LevelMet);

            if (Upgrade.Requires != null)
                AppendLine(sb, $"Once: {Upgrade.Requires.DisplayName}", requirements.PrerequisiteMet);

            restrictionsText.text = sb.ToString().TrimEnd();
        }

        private void AppendLine(StringBuilder sb, string text, bool met)
        {
            string hex = ColorUtility.ToHtmlStringRGB(met ? metColor : unmetColor);
            sb.Append("<color=#").Append(hex).Append('>').Append(text).AppendLine("</color>");
        }
    }
}
