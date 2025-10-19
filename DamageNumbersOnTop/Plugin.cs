using BepInEx;
using BepInEx.Logging;
using UnityEngine;

namespace DamageNumbersOnTop
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake() => HarmonyPatches.ApplyHarmonyPatches();
    }
}
