using HarmonyLib;
using MGSC;
using System;

namespace RedsOptionalTweaks.Patches.ShowCapsuleAmount
{
    /// <summary>
    /// Adds the amount of capsule drops that are currently available to the Call Capsule button.
    /// </summary>
    [HarmonyPatch(typeof(ManageRaidScreen), nameof(ManageRaidScreen.OnEnable))]
    public class ManageRaidScreen_OnEnable_Patch
    {

        public static bool Prepare()
        {
            return Plugin.DisableManager.IsFeatureEnabled(
                nameof(ModConfig.EnableShowCapsuleAmount),
                Plugin.Config.EnableShowCapsuleAmount);
        }

        public static void Postfix(ManageRaidScreen __instance)
        {

            if (!__instance.IsCapsuleAllowed()) return;

            AutonomousCapsuleDepartment department = __instance._magnumSpaceship.GetDepartment<AutonomousCapsuleDepartment>();
            if (department == null) return;

            int total = __instance._magnumSpaceship.AutonomousCapsuleChargesCount;
            int available = total - department._chargesOnCooldown.Count;

            __instance._capsuleButton.CaptionLabel.SetSuffix($" ({available} / {total})");

        }
    }


}

