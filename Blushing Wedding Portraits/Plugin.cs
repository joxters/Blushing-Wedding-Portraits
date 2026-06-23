using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Blushing_Wedding_Portraits;
using BokuMono;
using HarmonyLib;
using System;

namespace BlushingWeddingPortraits
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BasePlugin
    {
        internal static new ManualLogSource Log;
        internal static MessageTextData ogData = null;

        public override void Load()
        {
            Log = base.Log;
            Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_NAME} loaded!");
            var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
            harmony.PatchAll();
        }
        [HarmonyPatch(typeof(UIMessage))]
        public static class MsgPortraitsEps
        {
            [HarmonyPatch("Show", typeof(MessageTextData))]
            [HarmonyPrefix]
            public static void message(MessageTextData messageData)
            {
                ogData = messageData;
            }
        }
        [HarmonyPatch(typeof(UIMessage))]
        public static class ReplacePortraits
        {
            [HarmonyPatch("SetPortRait")]
            [HarmonyPrefix]
            public static void newPortrait(ref uint poseId, ref uint epsId)
            {
                if (ogData == null)
                {
                    return;
                }
                try
                {
                    uint lineId = ogData.MessageId;
                    uint[] iDoLineIds = new uint[]
                    {
                        106107070, 102107070, 112107070, 109107070, 104107070, 111107070, 108107070, 101107070, 103107070, 110107060, 105107070, 107107070
                    };
                    // In order
                    // Arata (106107070)
                    // Derek/Diluca (102107070)
                    // Diana/Deeana (112107070)
                    // Freya (109107070)
                    // Gabriel/Agi (104107070)
                    // Kagetsu/Kagetu (111107070)
                    // Jules/Ulysse (101107070)
                    // June/Enju (108107070)
                    // Lloyd (103107070)
                    // Maple (110107060)
                    // Samir/Schmitt (105107070)
                    // Sophie/Shellfa (107107070)
                    if (iDoLineIds.Contains(lineId))
                    {
                        poseId = 8;
                        epsId = 1;
                    } else
                    {
                        return;
                    }
                } catch (Exception e)
                {
                    Log.LogError($"Error {e.Message}");
                }
            }
        }
    }
}
