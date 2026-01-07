using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using System;
using DetailedRunStats.UI;
using DetailedRunStats.Patches;

namespace DetailedRunStats
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BasePlugin
    {
        public static Plugin Instance { get; private set; }
        public new static ManualLogSource Log { get; private set; }
        private Harmony _harmony;

        public override void Load()
        {
            Instance = this;
            Log = base.Log;

            Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loading!");

            // Register custom IL2CPP types
            try
            {
                ClassInjector.RegisterTypeInIl2Cpp<StatsPanel>();
                Log.LogInfo("Registered StatsPanel type with IL2CPP.");
            }
            catch (Exception ex)
            {
                Log.LogError($"Failed to register IL2CPP types: {ex}");
            }

            // Initialize scene change handler
            SceneChangeHandler.Initialize();

            // Discover DeathScreen methods before patching
            try
            {
                var deathScreenType = typeof(DeathScreen);
                Log.LogInfo($"=== DeathScreen Methods ===");
                var methods = deathScreenType.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly);
                foreach (var method in methods)
                {
                    Log.LogInfo($"  Method: {method.Name}({string.Join(", ", Array.ConvertAll(method.GetParameters(), p => p.ParameterType.Name))})");
                }
                Log.LogInfo($"=== End DeathScreen Methods ===");
            }
            catch (Exception ex)
            {
                Log.LogWarning($"Failed to discover DeathScreen methods: {ex.Message}");
            }

            // Apply Harmony patches
            _harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
            try
            {
                _harmony.PatchAll();
                Log.LogInfo("Harmony patches applied successfully.");
            }
            catch (Exception ex)
            {
                Log.LogError($"Failed to apply Harmony patches: {ex}");
            }

            Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} loaded successfully!");
        }

        public override bool Unload()
        {
            _harmony?.UnpatchSelf();
            SceneChangeHandler.Cleanup();
            return base.Unload();
        }
    }
}
