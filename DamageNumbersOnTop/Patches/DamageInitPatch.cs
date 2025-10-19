using System;
using System.Collections.Generic;
using System.Text;
using HarmonyLib;
using UnityEngine;

namespace DamageNumbersOnTop.Patches
{
    [HarmonyPatch(typeof(DamageNumberPopup))]
    [HarmonyPatch("Init", MethodType.Normal)]
    public static class DamageInitPatch
    {
        public static void Prefix(ref DamageNumberPopup __instance, int amount)
        {
            __instance.gameObject.layer = 5;
        }
    }
}
