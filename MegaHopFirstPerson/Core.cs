using Assets.Scripts.Actors.Player;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;

namespace MegaHopFirstPerson
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Core : BasePlugin
    {
        public const string PluginGuid = "com.fackord.MegaHopFirstPerson";
        public const string PluginName = "MegaHopFirstPerson";
        public const string PluginVersion = "1.0.0";

        public override void Load()
        {
            var harmony = new Harmony(PluginGuid);
            harmony.PatchAll();
            Log.LogInfo("MegaHopFirstPerson initialized.");
        }
    }

    public class FirstPersonManager
    {
        public static void PrepCamera()
        {
            var head = MyPlayer.Instance.transform.Find("Head");
            if (head != null)
            {
                Camera.main.transform.position = head.position;

                Camera.main.fieldOfView = 120;
            }
        }

    }

    [HarmonyPatch(typeof(MyPlayer), nameof(MyPlayer.Update))]
    public class DisablePlayerModel
    {
        public static void Postfix(MyPlayer __instance)
        {
            if (__instance != null)
            {
                if (__instance.gameObject != null)
                {
                    __instance.gameObject.transform.Find("Renderer").gameObject.SetActive(false);
                    FirstPersonManager.PrepCamera();
                }
            }
        }
    }
}