using HarmonyLib;
using MGSC;
using System.Collections.Generic;
using System.Reflection;

namespace RedsOptionalTweaks.Patches.OnlyEscOpensMenu
{
    [HarmonyPatch(typeof(SpaceHudScreen), nameof(SpaceHudScreen.Process))]
    internal static class SpaceHudScreen_Process_Patch
    {
        private static bool Prepare() => BackMenuInput.Prepare();

        private static IEnumerable<CodeInstruction> Transpiler(
            IEnumerable<CodeInstruction> instructions, MethodBase __originalMethod)
        {
            return BackMenuInput.Transpile(instructions, __originalMethod);
        }
    }
}
