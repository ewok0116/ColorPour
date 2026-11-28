using System;
using System.Collections.Generic;
using BottleFill.Core;
using BottleFill.Meta;
using BottleFill.Meta.Lab;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BottleFill.UI.Lab
{
    /// <summary>
    /// Main sahnesindeki laboratuvar: aktif alanin odasini gosterir, item'lari
    /// satin alinma durumuna gore acar, magazadaki esya kartlarini kurar.
    /// Alan listesinden eski bir alan secilirse o odayi sadece gostermek icin acar.
    /// Kural bilmez; LabModel'e sorar.
    /// </summary>
    public class LabScreen : MonoBehaviour
    {
        [SerializeField] private GameConfig config;

        [Tooltip("Gosterilen odanin olusturulacagi yer.")]
        [SerializeField] private Transform roomRoot;

        [Tooltip("Istege bagli: gosterilen laboratuvarin adini yazan yazi.")]
        [SerializeField] private TMP_Text themeTitle;

        [Header("Satin alma paneli")]
        [SerializeField] private LabUpgradeButton buttonPrefab;
        [SerializeField] private Transform buttonContainer;

        [Header("Tema tamamlandi (istege bagli)")]
        [Tooltip("Bossa yeni laboratuvara hemen gecilir.")]
        [SerializeField] private GameObject themeCompletedPanel;
        [SerializeField] private Button nextThemeButton;

        [Header("Eski alani gorme (istege bagli)")]
        [Tooltip("Eski bir alan gosterilirken gorunur; basinca su anki laboratuvara doner.")]
        [SerializeField] private Button backToCurrentButton;

        private readonly List<LabUpgradeButton> buttons = new List<LabUpgradeButton>();
        private LabItemView[] items = Array.Empty<LabItemView>();
        private GameObject room;
        private LabTheme shownTheme;
        private LabTheme pendingTheme;
        private LabModel lab;
        private Wallet wallet;

        private async void Start()
        {
            if (themeCompletedPanel != null) themeCompletedPanel.SetActive(false);
            if (nextThemeButton != null) nextThemeButton.onClick.AddListener(OnNextThemeClicked);
            if (backToCurrentButton != null)
            {
                backToCurrentButton.onClick.AddListener(ReturnToCurrent);
                backToCurrentButton.gameObject.SetActive(false);
            }

            try
            {
                var services = await GameServices.InitializeAsync(config);
                if (this == null) return;

                lab = services.Lab;
                wallet = services.Wallet;

                lab.Purchased += OnPurchased;
                lab.ThemeChanged += OnThemeChanged;
                wallet.Changed += OnCoinsChanged;

                ShowTheme(lab.CurrentTheme);
            }
            catch (Exception e)
            {
                Debug.LogException(e, this);
            }
        }

        // Servisler sahneden uzun yasar; sahne kapaninca aboneligi birakmazsak hata aliriz.
        private void OnDestroy()
        {
            if (lab != null)
            {
                lab.Purchased -= OnPurchased;
                lab.ThemeChanged -= OnThemeChanged;
            }
            if (wallet != null) wallet.Changed -= OnCoinsChanged;
        }

        /// <summary>Alan listesinden cagrilir: secilen alanin odasini sadece gostermek icin acar.</summary>
        public void ViewTheme(LabTheme theme)
        {
            if (lab == null || theme == null) return;
            ShowRoom(theme);
        }

        /// <summary>Su anki laboratuvara geri doner.</summary>
        public void ReturnToCurrent()
        {
            if (lab != null) ShowRoom(lab.CurrentTheme);
        }

        /// <summary>Hem odayi hem magazadaki esya kartlarini bu alana gore kurar.</summary>
        private void ShowTheme(LabTheme theme)
        {
            foreach (var button in buttons) Destroy(button.gameObject);
            buttons.Clear();

            if (theme != null)
            {
                foreach (var upgrade in theme.Upgrades)
                {
                    if (upgrade == null) continue;
                    var button = Instantiate(buttonPrefab, buttonContainer);
                    button.Setup(upgrade, OnBuyClicked);
                    buttons.Add(button);
                }
            }

            ShowRoom(theme);
        }

        /// <summary>Sadece odayi degistirir; magazadaki kartlar her zaman su anki alanda kalir.</summary>
        private void ShowRoom(LabTheme theme)
        {
            if (room != null) Destroy(room);
            room = null;
            items = Array.Empty<LabItemView>();
            shownTheme = theme;

            if (theme != null)
            {
                if (themeTitle != null) themeTitle.text = theme.DisplayName;

                if (theme.RoomPrefab != null)
                {
                    room = Instantiate(theme.RoomPrefab, roomRoot);
                    items = room.GetComponentsInChildren<LabItemView>(true);
                }
            }

            if (backToCurrentButton != null)
                backToCurrentButton.gameObject.SetActive(theme != lab.CurrentTheme);

            RefreshAll();
        }

        // Ekrani burada guncellemiyoruz; satin alma basariliysa Purchased olayi gelir.
        private void OnBuyClicked(LabUpgradeDefinition upgrade) => lab.TryPurchase(upgrade);

        private void OnPurchased(LabUpgradeDefinition upgrade)
        {
            // Eski bir alana bakarken bir sey alindiysa, alinani gorsun diye su anki odaya don.
            if (shownTheme != lab.CurrentTheme && pendingTheme == null) ShowRoom(lab.CurrentTheme);
            else RefreshAll();
        }

        private void OnCoinsChanged(int coins) => RefreshButtons();

        private void OnThemeChanged(LabTheme newTheme)
        {
            // Panel yoksa hemen gec; varsa oyuncu tamamlanmis laboratuvari gorsun, butona basinca gecsin.
            if (themeCompletedPanel == null)
            {
                ShowTheme(newTheme);
                return;
            }

            pendingTheme = newTheme;
            themeCompletedPanel.SetActive(true);
        }

        private void OnNextThemeClicked()
        {
            themeCompletedPanel.SetActive(false);
            if (pendingTheme != null) ShowTheme(pendingTheme);
            pendingTheme = null;
        }

        private void RefreshAll()
        {
            foreach (var item in items) item.Refresh(lab);
            RefreshButtons();
        }

        private void RefreshButtons()
        {
            foreach (var button in buttons)
                button.Refresh(lab.GetStatus(button.Upgrade), lab.GetRequirements(button.Upgrade));
        }
    }
}
