using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Il2CppInterop.Runtime.Attributes;
using DetailedRunStats.Helpers;
using DetailedRunStats.Patches;
using System;
using System.Text;
using Assets.Scripts.Menu.Shop;

namespace DetailedRunStats.UI
{
    /// <summary>
    /// UI component that displays player stats on the death screen.
    /// Simple single-text approach for reliability.
    /// </summary>
    public class StatsPanel : MonoBehaviour
    {
        // IL2CPP requires this constructor
        public StatsPanel(IntPtr ptr) : base(ptr) { }

        private TextMeshProUGUI _statsText;
        private static TMP_FontAsset _cachedFont;
        private static Material _cachedFontMaterial;

        [HideFromIl2Cpp]
        private static void CacheGameFont()
        {
            if (_cachedFont != null) return;

            // Find an existing TextMeshProUGUI in the scene and copy its font
            var existingTexts = UnityEngine.Object.FindObjectsOfType<TextMeshProUGUI>();
            foreach (var txt in existingTexts)
            {
                if (txt.font != null)
                {
                    _cachedFont = txt.font;
                    _cachedFontMaterial = txt.fontSharedMaterial;
                    Plugin.Log.LogInfo($"Found game font: {_cachedFont.name}");
                    return;
                }
            }

            Plugin.Log.LogWarning("Could not find any TextMeshPro font in scene!");
        }

        /// <summary>
        /// Initialize the stats panel UI (for creating from scratch).
        /// </summary>
        [HideFromIl2Cpp]
        public void Initialize()
        {
            try
            {
                CacheGameFont();
                CreateBackground();
                CreateHeader();
                CreateStatsText();

                Plugin.Log.LogInfo("StatsPanel initialized successfully.");
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Failed to initialize StatsPanel: {ex}");
            }
        }

        /// <summary>
        /// Initialize for a cloned panel - just add the stats text since the panel frame already exists.
        /// </summary>
        [HideFromIl2Cpp]
        public void InitializeForClonedPanel()
        {
            try
            {
                CacheGameFont();

                // For cloned panel, just create the stats text
                // The panel frame and styling is already there from the clone
                CreateStatsTextOnly();

                Plugin.Log.LogInfo("StatsPanel initialized for cloned panel.");
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Failed to initialize cloned StatsPanel: {ex}");
            }
        }

        [HideFromIl2Cpp]
        private void CreateStatsTextOnly()
        {
            // Create a single text object for all stats
            var textObj = new GameObject("StatsText");
            textObj.transform.SetParent(transform, false);

            // For scroll content, we need to set size properly
            // Use top-left anchor and set explicit size for scroll content
            var rectTransform = textObj.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0, 1); // Top-left anchor
            rectTransform.anchorMax = new Vector2(1, 1); // Top-right anchor
            rectTransform.pivot = new Vector2(0.5f, 1); // Pivot at top
            rectTransform.anchoredPosition = new Vector2(0, 0);
            rectTransform.sizeDelta = new Vector2(0, 800); // Set explicit height for content

            // Add TextMeshProUGUI component
            _statsText = textObj.AddComponent<TextMeshProUGUI>();

            if (_cachedFont != null)
            {
                _statsText.font = _cachedFont;
                if (_cachedFontMaterial != null)
                {
                    _statsText.fontSharedMaterial = _cachedFontMaterial;
                }
            }

            _statsText.fontSize = 14;
            _statsText.color = new Color(0.85f, 0.92f, 0.85f, 1f);
            _statsText.alignment = TextAlignmentOptions.TopLeft;
            _statsText.enableWordWrapping = true;
            _statsText.overflowMode = TextOverflowModes.Overflow;
            _statsText.lineSpacing = 4;
            _statsText.margin = new Vector4(15, 10, 15, 10); // Left, Top, Right, Bottom padding
            _statsText.text = "Loading stats...";

            _statsText.enabled = true;
            textObj.SetActive(true);

            // Force layout rebuild
            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);

            Plugin.Log.LogInfo($"Created stats text for cloned panel with font: {_statsText.font?.name ?? "NULL"}, parent: {transform.name}");
        }

        [HideFromIl2Cpp]
        private void CreateBackground()
        {
            // Main panel background - matches game's dark teal/green
            var bgImage = gameObject.AddComponent<Image>();
            bgImage.color = new Color(0.08f, 0.14f, 0.12f, 0.98f);

            // Create border frame
            CreateBorder();
        }

        [HideFromIl2Cpp]
        private void CreateBorder()
        {
            // Border color matching game UI (greenish tint)
            Color borderColor = new Color(0.25f, 0.45f, 0.35f, 1f);
            float borderWidth = 2f;

            // Top border
            CreateBorderEdge("TopBorder", new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1),
                new Vector2(0, -borderWidth), Vector2.zero, borderColor);

            // Bottom border
            CreateBorderEdge("BottomBorder", new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0),
                Vector2.zero, new Vector2(0, borderWidth), borderColor);

            // Left border
            CreateBorderEdge("LeftBorder", new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 0.5f),
                Vector2.zero, new Vector2(borderWidth, 0), borderColor);

            // Right border
            CreateBorderEdge("RightBorder", new Vector2(1, 0), new Vector2(1, 1), new Vector2(1, 0.5f),
                new Vector2(-borderWidth, 0), Vector2.zero, borderColor);

            // Corner accents (brighter)
            Color cornerColor = new Color(0.4f, 0.65f, 0.5f, 1f);
            float cornerSize = 8f;

            // Top-left corner
            CreateCorner("TopLeftCorner", new Vector2(0, 1), new Vector2(-1, 1), cornerSize, cornerColor);
            // Top-right corner
            CreateCorner("TopRightCorner", new Vector2(1, 1), new Vector2(1, 1), cornerSize, cornerColor);
            // Bottom-left corner
            CreateCorner("BottomLeftCorner", new Vector2(0, 0), new Vector2(-1, -1), cornerSize, cornerColor);
            // Bottom-right corner
            CreateCorner("BottomRightCorner", new Vector2(1, 0), new Vector2(1, -1), cornerSize, cornerColor);
        }

        [HideFromIl2Cpp]
        private void CreateBorderEdge(string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
            Vector2 offsetMin, Vector2 offsetMax, Color color)
        {
            var borderObj = new GameObject(name);
            borderObj.transform.SetParent(transform, false);

            var rect = borderObj.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;

            var img = borderObj.AddComponent<Image>();
            img.color = color;
        }

        [HideFromIl2Cpp]
        private void CreateCorner(string name, Vector2 anchor, Vector2 direction, float size, Color color)
        {
            var cornerObj = new GameObject(name);
            cornerObj.transform.SetParent(transform, false);

            var rect = cornerObj.AddComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(direction.x > 0 ? 1 : 0, direction.y > 0 ? 1 : 0);
            rect.sizeDelta = new Vector2(size, size);
            rect.anchoredPosition = Vector2.zero;

            var img = cornerObj.AddComponent<Image>();
            img.color = color;
        }

        [HideFromIl2Cpp]
        private void CreateHeader()
        {
            // Create header bar like other columns
            var headerObj = new GameObject("Header");
            headerObj.transform.SetParent(transform, false);

            var headerRect = headerObj.AddComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0, 1);
            headerRect.anchorMax = new Vector2(1, 1);
            headerRect.pivot = new Vector2(0.5f, 1);
            headerRect.sizeDelta = new Vector2(0, 32);
            headerRect.anchoredPosition = new Vector2(0, -2); // Offset for border

            // Header background - slightly darker than main panel
            var headerBg = headerObj.AddComponent<Image>();
            headerBg.color = new Color(0.06f, 0.10f, 0.09f, 1f);

            // Header bottom line (separator)
            var separatorObj = new GameObject("Separator");
            separatorObj.transform.SetParent(headerObj.transform, false);

            var sepRect = separatorObj.AddComponent<RectTransform>();
            sepRect.anchorMin = new Vector2(0, 0);
            sepRect.anchorMax = new Vector2(1, 0);
            sepRect.pivot = new Vector2(0.5f, 0);
            sepRect.sizeDelta = new Vector2(0, 1);
            sepRect.anchoredPosition = Vector2.zero;

            var sepImg = separatorObj.AddComponent<Image>();
            sepImg.color = new Color(0.25f, 0.45f, 0.35f, 1f);

            // Header text
            var headerTextObj = new GameObject("HeaderText");
            headerTextObj.transform.SetParent(headerObj.transform, false);

            var headerTextRect = headerTextObj.AddComponent<RectTransform>();
            headerTextRect.anchorMin = Vector2.zero;
            headerTextRect.anchorMax = Vector2.one;
            headerTextRect.offsetMin = Vector2.zero;
            headerTextRect.offsetMax = Vector2.zero;

            var headerText = headerTextObj.AddComponent<TextMeshProUGUI>();
            if (_cachedFont != null)
            {
                headerText.font = _cachedFont;
                if (_cachedFontMaterial != null)
                {
                    headerText.fontSharedMaterial = _cachedFontMaterial;
                }
            }
            headerText.text = "STATS";
            headerText.fontSize = 16;
            headerText.fontStyle = FontStyles.Bold;
            headerText.color = new Color(0.75f, 0.85f, 0.75f, 1f);
            headerText.alignment = TextAlignmentOptions.Center;
        }

        [HideFromIl2Cpp]
        private void CreateStatsText()
        {
            // Create a single text object for all stats
            var textObj = new GameObject("StatsText");
            textObj.transform.SetParent(transform, false);

            // Set up RectTransform below header with padding for borders
            var rectTransform = textObj.AddComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = new Vector2(10, 10); // Padding from border
            rectTransform.offsetMax = new Vector2(-10, -38); // Leave space for header + border

            // Add TextMeshProUGUI component
            _statsText = textObj.AddComponent<TextMeshProUGUI>();

            if (_cachedFont != null)
            {
                _statsText.font = _cachedFont;
                if (_cachedFontMaterial != null)
                {
                    _statsText.fontSharedMaterial = _cachedFontMaterial;
                }
            }

            _statsText.fontSize = 11;
            _statsText.color = new Color(0.85f, 0.92f, 0.85f, 1f);
            _statsText.alignment = TextAlignmentOptions.TopLeft;
            _statsText.enableWordWrapping = true;
            _statsText.overflowMode = TextOverflowModes.Truncate;
            _statsText.lineSpacing = 0;
            _statsText.text = "Loading stats...";

            // Ensure it renders
            _statsText.enabled = true;
            textObj.SetActive(true);

            Plugin.Log.LogInfo($"Created stats text with font: {_statsText.font?.name ?? "NULL"}");
        }

        /// <summary>
        /// Refresh all stat values from the cached player stats.
        /// </summary>
        [HideFromIl2Cpp]
        public void RefreshStats()
        {
            try
            {
                var playerStats = PlayerStatsCache.CachedPlayerStats;

                if (playerStats == null)
                {
                    Plugin.Log.LogWarning("No cached player stats available for refresh.");
                    if (_statsText != null)
                    {
                        _statsText.text = "Stats unavailable";
                    }
                    return;
                }

                var sb = new StringBuilder();

                // Defensive Stats
                sb.AppendLine("<color=#88DDAA><b>Defensive</b></color>");
                AppendStat(sb, "Max HP", playerStats, EStat.MaxHealth, "0");
                AppendStat(sb, "HP Regen", playerStats, EStat.HealthRegen, "0.0");
                AppendStat(sb, "Overheal", playerStats, EStat.Overheal, "0");
                AppendStat(sb, "Shield", playerStats, EStat.Shield, "0");
                AppendStat(sb, "Armor", playerStats, EStat.Armor, "%");
                AppendStat(sb, "Evasion", playerStats, EStat.Evasion, "%");
                AppendStat(sb, "Thorns", playerStats, EStat.Thorns, "0");
                sb.AppendLine();

                // Offensive Stats
                sb.AppendLine("<color=#FF9966><b>Offensive</b></color>");
                AppendStat(sb, "Damage", playerStats, EStat.DamageMultiplier, "x");
                AppendStat(sb, "Crit Chance", playerStats, EStat.CritChance, "%");
                AppendStat(sb, "Crit Damage", playerStats, EStat.CritDamage, "x");
                AppendStat(sb, "Attack Speed", playerStats, EStat.AttackSpeed, "x");
                AppendStat(sb, "Projectiles", playerStats, EStat.Projectiles, "0");
                AppendStat(sb, "Lifesteal", playerStats, EStat.Lifesteal, "%");
                sb.AppendLine();

                // Utility Stats
                sb.AppendLine("<color=#66CCFF><b>Utility</b></color>");
                AppendStat(sb, "Move Speed", playerStats, EStat.MoveSpeedMultiplier, "x");
                AppendStat(sb, "Jump Height", playerStats, EStat.JumpHeight, "x");
                AppendStat(sb, "Pickup Range", playerStats, EStat.PickupRange, "x");
                AppendStat(sb, "Luck", playerStats, EStat.Luck, "0");
                sb.AppendLine();

                // Economy Stats
                sb.AppendLine("<color=#FFDD66><b>Economy</b></color>");
                AppendStat(sb, "Gold Bonus", playerStats, EStat.GoldIncreaseMultiplier, "x");
                AppendStat(sb, "XP Bonus", playerStats, EStat.XpIncreaseMultiplier, "x");
                AppendStat(sb, "Shop Discount", playerStats, EStat.ShopPriceReduction, "%");

                if (_statsText != null)
                {
                    _statsText.text = sb.ToString();
                    Plugin.Log.LogInfo($"Stats text updated, length: {_statsText.text.Length}");
                }

                Plugin.Log.LogInfo("Stats refreshed successfully.");
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Error refreshing stats: {ex}");
                if (_statsText != null)
                {
                    _statsText.text = "Error loading stats";
                }
            }
        }

        [HideFromIl2Cpp]
        private void AppendStat(StringBuilder sb, string name, Assets.Scripts.Inventory__Items__Pickups.Stats.PlayerStatsNew stats, EStat stat, string format)
        {
            try
            {
                float value = stats.GetStat(stat);
                string formatted;

                if (format == "%")
                {
                    formatted = $"{value * 100:F0}%";
                }
                else if (format == "x")
                {
                    formatted = $"{value:F2}x";
                }
                else if (format == "0.0")
                {
                    formatted = $"{value:F1}";
                }
                else
                {
                    formatted = $"{value:F0}";
                }

                sb.AppendLine($"  {name}: <color=#88FF88>{formatted}</color>");
            }
            catch
            {
                sb.AppendLine($"  {name}: <color=#888888>N/A</color>");
            }
        }

        /// <summary>
        /// Set all stats to default placeholder values.
        /// </summary>
        [HideFromIl2Cpp]
        public void SetAllStatsToDefault()
        {
            if (_statsText != null)
            {
                _statsText.text = "Waiting for stats...";
            }
        }
    }
}
