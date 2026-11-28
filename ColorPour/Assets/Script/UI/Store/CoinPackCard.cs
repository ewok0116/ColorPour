using System;
using BottleFill.Meta.Store;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BottleFill.UI.Store
{
    /// <summary>Para sekmesinde tek bir para paketinin karti.</summary>
    [RequireComponent(typeof(Button))]
    public class CoinPackCard : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text coinsText;
        [SerializeField] private TMP_Text priceText;

        private Button button;

        public CoinPackDefinition Pack { get; private set; }

        public void Setup(CoinPackDefinition pack, string priceLabel, Action<CoinPackDefinition> onClick)
        {
            Pack = pack;
            button = GetComponent<Button>();

            if (nameText != null) nameText.text = pack.DisplayName;
            coinsText.text = $"{pack.Coins} para";
            priceText.text = priceLabel;

            if (icon != null)
            {
                icon.sprite = pack.Icon;
                icon.enabled = pack.Icon != null;
            }

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClick(pack));
        }

        public void SetInteractable(bool value) => button.interactable = value;
    }
}
