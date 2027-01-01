using APIExampleMod.PlayCosts;
using DiskCardGame;
using GBC;
using HarmonyLib;
using System.Collections;

namespace APIExampleMod.Patches;

// tag this class so the patcher will know to look for it
[HarmonyPatch]
internal static class PressurePatches {
    [HarmonyPostfix, HarmonyPatch(typeof(TurnManager), nameof(TurnManager.SetupPhase))]
    private static IEnumerator AddPressureResourceManagerAndInvokeSetup(IEnumerator __result, TurnManager __instance) {
        // add the pressure manager before initiating setup
        if (PressureResourceManager.Instance == null) {
            PressureResourceManager.m_Instance = __instance.gameObject.AddComponent<PressureResourceManager>();
        }
        yield return __result;
    }
    // since ResourcesManager.Setup can be overridden, we need to patch it and all its overrides
    [HarmonyPostfix]
    [HarmonyPatch(typeof(ResourcesManager), nameof(ResourcesManager.Setup))]
    [HarmonyPatch(typeof(Part3ResourcesManager), nameof(Part3ResourcesManager.Setup))]
    [HarmonyPatch(typeof(MagnificusResourcesManager), nameof(MagnificusResourcesManager.Setup))]
    [HarmonyPatch(typeof(PixelResourcesManager), nameof(PixelResourcesManager.Setup))]
    private static IEnumerator InvokePressureSetup(IEnumerator __result, TurnManager __instance) {
        yield return __result;
        if (PressureResourceManager.Instance != null) {
            yield return PressureResourceManager.Instance.Setup();
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(TurnManager), nameof(TurnManager.CleanupPhase))]
    private static IEnumerator CleanUpPressureManager(IEnumerator __result, TurnManager __instance) {
        if (PressureResourceManager.Instance != null) {
            yield return PressureResourceManager.Instance.CleanUp();
        }

        yield return __result;
    }

    [HarmonyPostfix, HarmonyPatch(typeof(TurnManager), nameof(TurnManager.PlayerTurn))]
    private static IEnumerator RaisePressureOnPlayerTurn(IEnumerator __result, TurnManager __instance) {
        if (PressureResourceManager.Instance != null) {
            // insert visuals here
            yield return PressureResourceManager.Instance.RaisePressure(1);
        }
        yield return __result;
    }
}