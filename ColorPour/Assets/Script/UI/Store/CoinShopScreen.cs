using System;
using System.Collections.Generic;
using BottleFill.Core;
using BottleFill.Core.Store;
using BottleFill.Meta.Store;
using TMPro;
using UnityEngine;

namespace BottleFill.UI.Store
{
    /// <summary>
    /// Magazanin para sekmesi: paket kartlarini olusturur, satin almayi baslatir,
    /// sonucu gosterir. Odeme kurallarini bilmez; CoinShop'a birakir.
    /// </summary>
    public class CoinShopScreen : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private CoinPackCard cardPrefab;
        [SerializeField] private Transform cardContainer;

        [Tooltip("Istege bagli: satin alma sonucunu gosteren yazi.")]
        [SerializeField] private TMP_Text statusText;

        private readonly List<CoinPackCard> cards = new List<CoinPackCard>();
        private CoinShop shop;

        private async void Start()
        {
            SetStatus("");

            try
            {
                var services = await GameServices.InitializeAsync(config);
                if (this == null) return;

                shop = services.CoinShop;

                foreach (var pack in config.CoinPacks)
                {
                    if (pack == null) continue;
                    var card = Instantiate(cardPrefab, cardContainer);
                    card.Setup(pack, shop.GetPriceText(pack), OnPackClicked);
                    cards.Add(card);
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e, this);
            }
        }

        private async void OnPackClicked(CoinPackDefinition pack)
        {
            SetCardsInteractable(false);
            SetStatus("Isleniyor...");

            try
            {
                var result = await shop.BuyAsync(pack);
                if (this == null) return;

                SetStatus(result switch
                {
                    PurchaseResult.Success => $"+{pack.Coins} para eklendi",
                    PurchaseResult.Cancelled => "Satin alma iptal edildi",
                    _ => "Satin alma basarisiz oldu"
                });
            }
            catch (Exception e)
            {
                Debug.LogException(e, this);
                if (this != null) SetStatus("Satin alma basarisiz oldu");
            }
            finally
            {
                if (this != null) SetCardsInteractable(true);
            }
        }

        private void SetCardsInteractable(bool value)
        {
            foreach (var card in cards) card.SetInteractable(value);
        }

        private void SetStatus(string message)
        {
            if (statusText != null) statusText.text = message;
        }
    }
}
