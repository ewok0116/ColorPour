using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BottleFill.Core.Save;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BottleFill.Core
{
    /// <summary>
    /// Test paneli: sol alttaki DEBUG butonuyla acilir. Parayi, levelleri ve
    /// laboratuvari sifirlamak veya hizlica ilerletmek icin.
    /// Sahneye eklemeye gerek yok, kendiliginden olusur.
    /// Sadece editorde ve Development Build'de calisir; yayin surumunde hic olusmaz.
    /// </summary>
    public class DebugMenu : MonoBehaviour
    {
        private const float ReferenceHeight = 1920f;

        private bool open;
        private bool busy;
        private GUIStyle buttonStyle;
        private GUIStyle labelStyle;
        private GUIStyle boxStyle;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Create()
        {
            if (!Debug.isDebugBuild) return;

            var go = new GameObject("DebugMenu");
            go.AddComponent<DebugMenu>();
            DontDestroyOnLoad(go);
        }

        private void OnGUI()
        {
            // Ekran boyutundan bagimsiz ayni buyuklukte gorunsun.
            float scale = Screen.height / ReferenceHeight;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float width = Screen.width / scale;
            EnsureStyles();

            if (!open)
            {
                if (GUI.Button(new Rect(20, ReferenceHeight - 130, 170, 100), "DEBUG", buttonStyle))
                    open = true;
                return;
            }

            GUILayout.BeginArea(new Rect(40, 160, width - 80, ReferenceHeight - 320), boxStyle);

            if (!GameServices.IsReady)
            {
                GUILayout.Label("Servisler henuz hazir degil...", labelStyle);
                if (GUILayout.Button("Kapat", buttonStyle)) open = false;
                GUILayout.EndArea();
                return;
            }

            var services = GameServices.Instance;
            int levelCount = services.Config.CreateLevelRepository().LevelCount;
            int owned = 0;
            foreach (var _ in services.Lab.OwnedIds) owned++;

            GUILayout.Label($"Para: {services.Wallet.Coins}", labelStyle);
            GUILayout.Label($"Tamamlanan level: {services.Progress.HighestUnlocked} / {levelCount}", labelStyle);
            GUILayout.Label($"Alinan lab item: {owned}", labelStyle);
            GUILayout.Space(20);

            GUI.enabled = !busy;

            if (GUILayout.Button("HER SEYI SIFIRLA", buttonStyle))
                Apply(d =>
                {
                    d.coins = 0;
                    d.highestUnlockedLevel = 0;
                    d.ownedLabUpgrades.Clear();
                });

            GUILayout.Space(20);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("+500 Para", buttonStyle)) services.Wallet.Add(500);
            if (GUILayout.Button("Para = 0", buttonStyle)) Apply(d => d.coins = 0);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Level -1", buttonStyle))
                Apply(d => d.highestUnlockedLevel = Mathf.Max(0, d.highestUnlockedLevel - 1));
            if (GUILayout.Button("Level +1", buttonStyle))
                Apply(d => d.highestUnlockedLevel = Mathf.Min(levelCount, d.highestUnlockedLevel + 1));
            GUILayout.EndHorizontal();

            if (GUILayout.Button("Tum levelleri ac", buttonStyle))
                Apply(d => d.highestUnlockedLevel = levelCount);

            GUILayout.Space(20);

            if (GUILayout.Button("Laboratuvari sifirla", buttonStyle))
                Apply(d => d.ownedLabUpgrades.Clear());

            if (GUILayout.Button("Bu laboratuvari tamamla", buttonStyle))
            {
                var ids = new List<string>();
                var theme = services.Lab.CurrentTheme;
                if (theme != null)
                    foreach (var upgrade in theme.Upgrades)
                        if (upgrade != null) ids.Add(upgrade.Id);

                Apply(d =>
                {
                    foreach (var id in ids)
                        if (!d.ownedLabUpgrades.Contains(id)) d.ownedLabUpgrades.Add(id);
                });
            }

            GUILayout.Space(20);

            if (GUILayout.Button("Sahneyi yeniden yukle", buttonStyle)) ReloadScene();

            GUI.enabled = true;
            if (GUILayout.Button("Kapat", buttonStyle)) open = false;

            GUILayout.EndArea();
        }

        private async void Apply(Action<PlayerData> change)
        {
            busy = true;
            try
            {
                await GameServices.RewriteSaveForTestingAsync(change);
                ReloadScene();
            }
            catch (Exception e)
            {
                Debug.LogException(e, this);
            }
            finally
            {
                busy = false;
            }
        }

        private static void ReloadScene() =>
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        private void EnsureStyles()
        {
            if (buttonStyle != null) return;

            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 40, fixedHeight = 100 };
            labelStyle = new GUIStyle(GUI.skin.label) { fontSize = 40 };
            labelStyle.normal.textColor = Color.white;

            var background = new Texture2D(1, 1);
            background.SetPixel(0, 0, new Color(0f, 0f, 0f, 0.85f));
            background.Apply();

            boxStyle = new GUIStyle(GUI.skin.box) { padding = new RectOffset(30, 30, 30, 30) };
            boxStyle.normal.background = background;
        }
    }
}
