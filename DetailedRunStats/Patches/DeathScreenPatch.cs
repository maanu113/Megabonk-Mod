using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using DetailedRunStats.UI;
using System;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Actors.Player;

namespace DetailedRunStats.Patches
{
    /// <summary>
    /// Patches for the DeathScreen to inject our stats panel.
    /// </summary>
    [HarmonyPatch(typeof(DeathScreen))]
    internal static class DeathScreenPatch
    {
        private static StatsPanel _statsPanel;
        private static GameObject _statsPanelObject;

        /// <summary>
        /// Called when the death screen starts - cache stats here while player still exists.
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch("StartDeathScreen")]
        private static void StartDeathScreen_Postfix(DeathScreen __instance)
        {
            try
            {
                Plugin.Log.LogInfo("DeathScreen StartDeathScreen - caching stats.");

                // Cache player stats when death screen opens (player still exists)
                PlayerStatsCache.CachePlayerStats();

                // Store reference to death screen for later
                _cachedDeathScreen = __instance;
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Failed to cache stats on StartDeathScreen: {ex}");
            }
        }

        private static DeathScreen _cachedDeathScreen;

        /// <summary>
        /// Called when ShowStats is called - create our panel here when stats window is shown.
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch("ShowStats")]
        private static void ShowStats_Postfix(DeathScreen __instance)
        {
            try
            {
                Plugin.Log.LogInfo("DeathScreen ShowStats - creating stats panel.");

                CreateStatsPanel(__instance.transform);
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Failed to create stats panel on ShowStats: {ex}");
            }
        }

        /// <summary>
        /// Called when going back to menu - cleanup.
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch("GoToMenu")]
        private static void GoToMenu_Postfix()
        {
            CleanupPanel("GoToMenu");
        }

        /// <summary>
        /// Called when restarting - cleanup.
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch("Restart")]
        private static void Restart_Postfix()
        {
            CleanupPanel("Restart");
        }

        private static void CleanupPanel(string reason)
        {
            try
            {
                if (_statsPanelObject != null)
                {
                    UnityEngine.Object.Destroy(_statsPanelObject);
                    _statsPanelObject = null;
                    _statsPanel = null;
                    Plugin.Log.LogInfo($"Stats panel destroyed on {reason}.");
                }
                PlayerStatsCache.Clear();
                _cachedDeathScreen = null;
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Error cleaning up stats panel: {ex}");
            }
        }

        private static void CreateStatsPanel(Transform parent)
        {
            // Check if panel already exists
            if (_statsPanelObject != null)
            {
                Plugin.Log.LogInfo("Stats panel already exists, refreshing.");
                _statsPanel?.RefreshStats();
                return;
            }

            var deathScreen = parent.GetComponent<DeathScreen>();

            if (deathScreen != null && deathScreen.statsWindow != null)
            {
                // Find an existing panel to clone (W_Quests or W_Stats)
                GameObject templatePanel = null;
                for (int i = 0; i < deathScreen.statsWindow.transform.childCount; i++)
                {
                    var child = deathScreen.statsWindow.transform.GetChild(i);
                    Plugin.Log.LogInfo($"  Child {i}: {child.name}");

                    // Prefer W_Quests as template since it's simpler
                    if (child.name == "W_Quests")
                    {
                        templatePanel = child.gameObject;
                        Plugin.Log.LogInfo($"Using W_Quests as template");
                        break;
                    }
                }

                if (templatePanel != null)
                {
                    // Clone the template panel
                    _statsPanelObject = UnityEngine.Object.Instantiate(templatePanel, deathScreen.statsWindow.transform);
                    _statsPanelObject.name = "W_DetailedStats";

                    // Position it after the original panels
                    _statsPanelObject.transform.SetAsLastSibling();

                    // Log all children of the cloned panel for debugging
                    Plugin.Log.LogInfo($"Cloned panel children:");
                    LogHierarchy(_statsPanelObject.transform, "  ");

                    // Clear the cloned content and add our stats panel
                    ClearAndSetupClonedPanel(_statsPanelObject);

                    Plugin.Log.LogInfo("Stats panel cloned and setup successfully.");
                    return;
                }
            }

            // Fallback: create from scratch if cloning fails
            Plugin.Log.LogWarning("Could not clone template panel, creating from scratch");
            CreateStatsPanelFromScratch(deathScreen?.statsWindow?.transform ?? parent);
        }

        private static void LogHierarchy(Transform t, string indent)
        {
            Plugin.Log.LogInfo($"{indent}{t.name} (active: {t.gameObject.activeSelf})");
            for (int i = 0; i < t.childCount; i++)
            {
                LogHierarchy(t.GetChild(i), indent + "  ");
            }
        }

        private static void ClearAndSetupClonedPanel(GameObject panel)
        {
            // Explore blocksUi for run stats
            if (_cachedDeathScreen != null && _cachedDeathScreen.blocksUi != null)
            {
                Plugin.Log.LogInfo("=== Exploring blocksUi for run stats ===");
                var blocksUi = _cachedDeathScreen.blocksUi;
                var buiType = blocksUi.GetType();
                var props = buiType.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                foreach (var prop in props)
                {
                    try
                    {
                        var val = prop.GetValue(blocksUi);
                        Plugin.Log.LogInfo($"  blocksUi.{prop.Name} = {val}");
                    }
                    catch { }
                }
                var fields = buiType.GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                foreach (var field in fields)
                {
                    try
                    {
                        var val = field.GetValue(blocksUi);
                        Plugin.Log.LogInfo($"  blocksUi.{field.Name} (field) = {val}");
                    }
                    catch { }
                }
            }

            // Explore MyPlayer for run stats
            if (PlayerStatsCache.CachedMyPlayer != null)
            {
                Plugin.Log.LogInfo("=== Exploring MyPlayer for run stats ===");
                var cachedMp = PlayerStatsCache.CachedMyPlayer;
                var mpType = cachedMp.GetType();
                var props = mpType.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                foreach (var prop in props)
                {
                    try
                    {
                        var val = prop.GetValue(cachedMp);
                        if (val != null && (prop.Name.ToLower().Contains("kill") || prop.Name.ToLower().Contains("gold") ||
                            prop.Name.ToLower().Contains("xp") || prop.Name.ToLower().Contains("damage") ||
                            prop.Name.ToLower().Contains("level") || prop.Name.ToLower().Contains("stat")))
                        {
                            Plugin.Log.LogInfo($"  MyPlayer.{prop.Name} = {val}");
                        }
                    }
                    catch { }
                }
            }

            // Find the header text and update it
            var headerTexts = panel.GetComponentsInChildren<TextMeshProUGUI>(true);
            foreach (var txt in headerTexts)
            {
                Plugin.Log.LogInfo($"Found TMP text: '{txt.text}' on {txt.gameObject.name}");

                // Update header text
                if (txt.text.ToUpper().Contains("QUEST") || txt.gameObject.name.ToLower().Contains("header") || txt.gameObject.name.ToLower().Contains("title"))
                {
                    txt.text = "STATS";
                    Plugin.Log.LogInfo($"Updated header to 'STATS'");
                }
            }

            // Find content area and clear it / add our stats
            // Look for a ScrollRect or content container
            var scrollRect = panel.GetComponentInChildren<ScrollRect>(true);
            Transform contentParent = null;

            if (scrollRect != null)
            {
                contentParent = scrollRect.content;
                Plugin.Log.LogInfo($"Found ScrollRect, content: {contentParent?.name}");
            }

            // If no scroll rect, look for a "Content" child
            if (contentParent == null)
            {
                contentParent = panel.transform.Find("Content");
                if (contentParent == null)
                {
                    // Try to find any child that contains content
                    for (int i = 0; i < panel.transform.childCount; i++)
                    {
                        var child = panel.transform.GetChild(i);
                        if (child.name.ToLower().Contains("content") || child.name.ToLower().Contains("scroll"))
                        {
                            contentParent = child;
                            break;
                        }
                    }
                }
            }

            if (contentParent != null)
            {
                // Clear existing content
                for (int i = contentParent.childCount - 1; i >= 0; i--)
                {
                    UnityEngine.Object.Destroy(contentParent.GetChild(i).gameObject);
                }
                Plugin.Log.LogInfo($"Cleared content from {contentParent.name}");

                // Add our stats panel component to the content area
                _statsPanel = contentParent.gameObject.AddComponent<StatsPanel>();
            }
            else
            {
                // Add directly to panel if no content area found
                Plugin.Log.LogInfo("No content area found, adding stats directly to panel");
                _statsPanel = panel.AddComponent<StatsPanel>();
            }

            _statsPanel.InitializeForClonedPanel();
            _statsPanel.RefreshStats();
        }

        private static void CreateStatsPanelFromScratch(Transform targetParent)
        {
            _statsPanelObject = new GameObject("DetailedRunStatsPanel");
            _statsPanelObject.transform.SetParent(targetParent, false);

            var rectTransform = _statsPanelObject.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0.76f, 0.05f);
            rectTransform.anchorMax = new Vector2(0.99f, 0.95f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;

            _statsPanelObject.SetActive(true);

            _statsPanel = _statsPanelObject.AddComponent<StatsPanel>();
            _statsPanel.Initialize();
            _statsPanel.RefreshStats();

            Plugin.Log.LogInfo("Stats panel created from scratch.");
        }

        public static void Cleanup()
        {
            if (_statsPanelObject != null)
            {
                UnityEngine.Object.Destroy(_statsPanelObject);
                _statsPanelObject = null;
                _statsPanel = null;
            }
        }
    }

    /// <summary>
    /// Helper to find and cache player stats.
    /// </summary>
    internal static class PlayerStatsCache
    {
        public static PlayerStatsNew CachedPlayerStats { get; private set; }
        public static MyPlayer CachedMyPlayer { get; private set; }

        /// <summary>
        /// Try to cache PlayerStatsNew.
        /// Called when death screen opens.
        /// </summary>
        public static void CachePlayerStats()
        {
            try
            {
                Plugin.Log.LogInfo("Attempting to find PlayerStatsNew...");

                // Find MyPlayer and get stats via MyPlayer.inventory.playerStats
                MyPlayer myPlayer = null;
                var allGOs = UnityEngine.Object.FindObjectsOfType<GameObject>();
                foreach (var go in allGOs)
                {
                    try
                    {
                        var mp = go.GetComponent<MyPlayer>();
                        if (mp != null)
                        {
                            myPlayer = mp;
                            CachedMyPlayer = mp;
                            Plugin.Log.LogInfo($"Found MyPlayer on GameObject: {go.name}");
                            break;
                        }
                    }
                    catch { }
                }

                if (myPlayer != null)
                {
                    // Direct access: MyPlayer.inventory.playerStats
                    try
                    {
                        var inventory = myPlayer.inventory;
                        if (inventory != null)
                        {
                            Plugin.Log.LogInfo("Got PlayerInventory from MyPlayer.inventory");

                            var playerStatsProp = inventory.GetType().GetProperty("playerStats");
                            if (playerStatsProp != null)
                            {
                                CachedPlayerStats = playerStatsProp.GetValue(inventory) as PlayerStatsNew;
                                if (CachedPlayerStats != null)
                                {
                                    Plugin.Log.LogInfo("SUCCESS! Cached PlayerStatsNew from MyPlayer.inventory.playerStats");

                                    // Log some actual stat values to verify
                                    try
                                    {
                                        float maxHp = CachedPlayerStats.GetStat(EStat.MaxHealth);
                                        float damage = CachedPlayerStats.GetStat(EStat.DamageMultiplier);
                                        float critChance = CachedPlayerStats.GetStat(EStat.CritChance);
                                        Plugin.Log.LogInfo($"Sample stats - MaxHP: {maxHp}, Damage: {damage}, CritChance: {critChance}");
                                    }
                                    catch (Exception ex)
                                    {
                                        Plugin.Log.LogWarning($"Error reading sample stats: {ex.Message}");
                                    }

                                    return;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Plugin.Log.LogWarning($"Error accessing MyPlayer.inventory.playerStats: {ex.Message}");
                    }
                }
                else
                {
                    Plugin.Log.LogWarning("MyPlayer not found.");
                }

                CachedPlayerStats = null;
                Plugin.Log.LogInfo("Stats panel will show placeholder values.");
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Error in CachePlayerStats: {ex}");
            }
        }

        public static void SetStats(PlayerStatsNew stats)
        {
            CachedPlayerStats = stats;
        }

        public static void Clear()
        {
            CachedPlayerStats = null;
        }
    }

    /// <summary>
    /// Scene change handler for additional logging and state management.
    /// </summary>
    internal static class SceneChangeHandler
    {
        private static bool _initialized = false;

        public static void Initialize()
        {
            if (_initialized) return;

            SceneManager.add_sceneLoaded((Action<Scene, LoadSceneMode>)OnSceneLoaded);
            _initialized = true;
            Plugin.Log.LogInfo("Scene change handler initialized.");
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Plugin.Log.LogInfo($"Scene loaded: {scene.name}");
        }

        public static void Cleanup()
        {
            DeathScreenPatch.Cleanup();
        }
    }
}
