using System.Collections.Generic;
using BottleFill.Core;
using BottleFill.Meta.Lab;
using BottleFill.UI.Lab;
using UnityEngine;
using UnityEngine.UI;

namespace BottleFill.UI.Area
{
    /// <summary>
    /// Alan listesi paneli: tum laboratuvarlari durumlariyla gosterir.
    /// Tamamlanmis ya da su anki bir alana dokununca o oda gosterilir ve panel kapanir.
    /// Her acilista kartlar guncel durumla yeniden kurulur.
    /// </summary>
    public class AreaPanel : MonoBehaviour
    {
        [SerializeField] private Button closeButton;
        [SerializeField] private AreaCard cardPrefab;
        [SerializeField] private Transform cardContainer;
        [SerializeField] private LabScreen labScreen;

        private readonly List<AreaCard> cards = new List<AreaCard>();
        private bool wired;
        private bool opening;

        // Sahnede acik birakilsa bile oyun kapali baslasin.
        private void Awake()
        {
            if (!opening) gameObject.SetActive(false);
        }

        /// <summary>Area butonunun OnClick'ine baglanir.</summary>
        public void Open()
        {
            if (!GameServices.IsReady) return;

            if (!wired)
            {
                wired = true;
                closeButton.onClick.AddListener(Close);
            }

            opening = true;
            gameObject.SetActive(true);
            opening = false;

            BuildCards();
        }

        public void Close() => gameObject.SetActive(false);

        private void BuildCards()
        {
            foreach (var card in cards) Destroy(card.gameObject);
            cards.Clear();

            var services = GameServices.Instance;
            var lab = services.Lab;
            var catalog = services.Config.LabCatalog;
            if (catalog == null) return;

            foreach (var theme in catalog.Themes)
            {
                if (theme == null) continue;

                var (owned, total) = lab.GetThemeProgress(theme);
                var card = Instantiate(cardPrefab, cardContainer);
                card.Setup(theme, lab.GetThemeState(theme), owned, total, OnCardClicked);
                cards.Add(card);
            }
        }

        private void OnCardClicked(LabTheme theme)
        {
            labScreen.ViewTheme(theme);
            Close();
        }
    }
}
