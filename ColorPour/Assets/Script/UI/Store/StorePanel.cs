using UnityEngine;
using UnityEngine.UI;

namespace BottleFill.UI.Store
{
    /// <summary>
    /// Tam ekran magaza paneli: sekmeler arasinda gecis, acma ve kapama.
    /// Sekmelerin icerigini bilmez; sadece hangi sayfanin gorunecegine karar verir.
    /// </summary>
    public class StorePanel : MonoBehaviour
    {
        public enum Tab { Lab, Coins }

        [SerializeField] private Button closeButton;

        [Header("Sekmeler")]
        [SerializeField] private Button labTabButton;
        [SerializeField] private Button coinsTabButton;
        [SerializeField] private GameObject labPage;
        [SerializeField] private GameObject coinsPage;

        private bool wired;

        /// <summary>Shop butonunun OnClick'ine baglanir. Laboratuvar sekmesiyle acar.</summary>
        public void Open() => Open(Tab.Lab);

        /// <summary>Dogrudan para sekmesiyle acar; ornegin para yetmediginde.</summary>
        public void OpenCoins() => Open(Tab.Coins);

        public void Open(Tab tab)
        {
            WireButtons();
            gameObject.SetActive(true);
            ShowTab(tab);
        }

        public void Close() => gameObject.SetActive(false);

        private void WireButtons()
        {
            if (wired) return;
            wired = true;

            closeButton.onClick.AddListener(Close);
            labTabButton.onClick.AddListener(() => ShowTab(Tab.Lab));
            coinsTabButton.onClick.AddListener(() => ShowTab(Tab.Coins));
        }

        private void ShowTab(Tab tab)
        {
            labPage.SetActive(tab == Tab.Lab);
            coinsPage.SetActive(tab == Tab.Coins);

            // Acik olan sekmenin butonu basilamaz; Disabled Color ile secili gibi gorunur.
            labTabButton.interactable = tab != Tab.Lab;
            coinsTabButton.interactable = tab != Tab.Coins;
        }
    }
}
