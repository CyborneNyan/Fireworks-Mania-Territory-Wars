using FireworksMania.Core.Messaging;
using UnityEngine;
#if GAME_API_2026
using UiMode = FireworksMania.Core.Messaging.MessengerEventChangeUIModeStruct;
#else
// Mod Tools 2025.12.8 expose only the class. The game still listens to both.
using UiMode = FireworksMania.Core.Messaging.MessengerEventChangeUIMode;
#endif

namespace Timo.TerritoryWars
{
    internal sealed class ProbeMenu
    {
        private static readonly Color Panel = new Color32(16, 24, 40, 250);
        private static readonly Color Row = new Color32(32, 46, 67, 255);
        private static readonly Color Muted = new Color32(178, 197, 217, 255);
        private static readonly Color Mint = new Color32(91, 237, 191, 255);
        private static readonly Color Coral = new Color32(255, 142, 116, 255);
        private GUIStyle label;
        private bool open;
        private float hintUntil;

        public void ShowHint() => hintUntil = Time.unscaledTime + 10f;

        public void Toggle()
        {
            if (open)
            {
                Close();
                return;
            }
            // Leave inventory, pause and other cursor-based menus alone.
            if (Cursor.visible && Cursor.lockState != CursorLockMode.Locked)
                return;
            hintUntil = 0;
            open = true;
            Messenger.Broadcast(new UiMode(true, false));
        }

        public void Close()
        {
            if (!open)
                return;
            open = false;
            Messenger.Broadcast(new UiMode(false, true));
        }

        // Only the primary host button requests a change to the shared test.
        public bool Draw(bool host, int players, ulong id, int hp)
        {
            bool active = hp > 0;
            if (!open && !active && Time.unscaledTime >= hintUntil)
                return false;

            if (label == null)
                label = new GUIStyle(GUI.skin.label) { padding = new RectOffset(), wordWrap = false };

            var previous = GUI.matrix;
            var tint = GUI.color;
            float scale = Mathf.Min(Screen.width / 640f, Mathf.Max(0.75f, Screen.height / 900f));
            scale = Mathf.Min(scale, Screen.height / 420f);
            if (scale <= 0f)
                return false;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            float center = Screen.width / (2 * scale);
            try
            {
                if (!open)
                {
                    if (active)
                    {
                        Fill(new Rect(center - 192, 24, 384, 58), Panel);
                        Fill(new Rect(center - 192, 24, 4, 58), Mint);
                        Text(new Rect(center - 170, 24, 200, 58), $"Test {id}   ·   F8 Menü", 16, Muted);
                        Text(new Rect(center + 30, 24, 144, 58), $"{hp} Test-HP", 22, Mint, true, TextAnchor.MiddleRight);
                    }
                    else
                    {
                        Fill(new Rect(center - 146, 24, 292, 44), Panel);
                        Text(new Rect(center - 146, 24, 292, 44), "F8    Territory Wars öffnen", 17, Mint, true, TextAnchor.MiddleCenter);
                    }
                    return false;
                }

                float left = center - 254;
                float top = Screen.height / (2 * scale) - 178;
                GUI.BeginGroup(new Rect(left, top, 508, 356));
                try
                {
                    Fill(new Rect(0, 0, 508, 356), Panel);
                    Fill(new Rect(0, 0, 508, 4), Mint);
                    Text(new Rect(28, 22, 300, 24), "NETZWERKTEST   /   0.2.0", 13, Mint, true);
                    Text(new Rect(28, 48, 340, 44), "Territory Wars", 31, Color.white, true);
                    Text(new Rect(360, 48, 120, 44), host ? "Host" : "Gast", 17, Muted, true, TextAnchor.MiddleRight);
                    Fill(new Rect(28, 110, 452, 64), Row);
                    Text(new Rect(44, 110, 185, 64), $"{players} Spieler", 19, Color.white, true);
                    Text(new Rect(209, 110, 254, 64), active ? $"Test {id}  ·  {hp} HP" : "Bereit", 17, Mint, true, TextAnchor.MiddleRight);

                    string detail = players < 2 ? "Allein bleibt der Testwert bei 100 HP."
                        : "Ab zwei Spielern sinkt der Wert nach 5 s auf 70 HP.";
                    Text(new Rect(28, 187, 452, 26), detail, 16, Color.white);
                    Text(new Rect(28, 214, 452, 25), "Die Lebenspunkte der Spieler bleiben unverändert.", 15, Muted);
                    if (host)
                    {
                        if (Button(new Rect(28, 260, 282, 50), active ? "Test beenden" : "Test starten",
                            active ? Coral : Mint, Panel))
                            return true;
                    }
                    else
                        Text(new Rect(28, 260, 282, 50), "Der Host steuert den Test.", 16, Muted);

                    if (Button(new Rect(322, 260, 158, 50), "Schließen", Row, Color.white))
                        Close();
                    Text(new Rect(28, 317, 452, 28), "F8   Menü öffnen oder schließen", 13, Muted);
                    return false;
                }
                finally { GUI.EndGroup(); }
            }
            finally
            {
                GUI.matrix = previous;
                GUI.color = tint;
            }
        }

        private bool Button(Rect rect, string title, Color background, Color foreground)
        {
            bool hover = rect.Contains(Event.current.mousePosition);
            Fill(rect, hover ? Color.Lerp(background, Color.white, 0.18f) : background);
            Text(rect, title, 17, foreground, true, TextAnchor.MiddleCenter);
            return GUI.Button(rect, GUIContent.none, GUIStyle.none);
        }

        private static void Fill(Rect rect, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        private void Text(Rect rect, string value, int size, Color color, bool bold = false,
            TextAnchor align = TextAnchor.MiddleLeft)
        {
            label.fontSize = size;
            label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            label.alignment = align;
            label.normal.textColor = color;
            GUI.Label(rect, value, label);
        }
    }
}
