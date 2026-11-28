using System;
using BottleFill.Meta.Lab;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BottleFill.UI.Area
{
    /// <summary>Alan listesinde tek bir alanin karti.</summary>
    [RequireComponent(typeof(Button))]
    public class AreaCard : MonoBehaviour
    {
        [SerializeField] private Image preview;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text rangeText;
        [SerializeField] private TMP_Text statusText;

        [Tooltip("Istege bagli: kilitli alanlarin uzerinde gorunecek obje, orn. kilit ikonu.")]
        [SerializeField] private GameObject lockedOverlay;

        public void Setup(LabTheme theme, ThemeState state, int owned, int total, Action<LabTheme> onClick)
        {
            nameText.text = theme.DisplayName;
            rangeText.text = $"Level {theme.FirstLevel} - {theme.LastLevel}";

            statusText.text = state switch
            {
                ThemeState.Completed => "Tamamlandi",
                ThemeState.Current => $"Su anki alan: {owned}/{total}",
                _ => "Kilitli"
            };

            if (preview != null)
            {
                preview.sprite = theme.Preview;
                preview.enabled = theme.Preview != null;
            }

            if (lockedOverlay != null) lockedOverlay.SetActive(state == ThemeState.Locked);

            var button = GetComponent<Button>();
            button.interactable = state != ThemeState.Locked;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClick(theme));
        }
    }
}
