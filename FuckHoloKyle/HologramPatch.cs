using ABI_RC.Systems.Lookalikes;
using HarmonyLib;

namespace Moe.Sli.FuckHoloKyle;

[HarmonyPatch(typeof(LocalLookalikeRig), "SetLook")]
internal static class HologramPatch
{
    private static void Prefix(ref bool hologram, bool failed) => hologram &= failed;
}
