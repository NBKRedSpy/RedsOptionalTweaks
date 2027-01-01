using HarmonyLib;
using MGSC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;

namespace RedsOptionalTweaks.Patches.OnlyEscOpensMenu
{
    internal static class BackMenuInput
    {
        internal static bool Prepare()
        {
            try
            {
                return Plugin.DisableManager.IsFeatureEnabled(
                    nameof(ModConfig.EnableOnlyEscOpensMenu),
                    Plugin.Config.EnableOnlyEscOpensMenu);
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError(ex, "Error preparing OnlyEscOpensMenu");
                return false;
            }
        }

        internal static IEnumerable<CodeInstruction> Transpile(
            IEnumerable<CodeInstruction> instructions, MethodBase originalMethod)
        {
            var codes = instructions.ToList();
            try
            {
                var matcher = new CodeMatcher(codes)
                    .MatchStartForward(
                        new CodeMatch(OpCodes.Ldstr, "Back"),
                        new CodeMatch(OpCodes.Ldstr, "UI"),
                        new CodeMatch(OpCodes.Ldc_I4_0),
                        new CodeMatch(OpCodes.Callvirt, AccessTools.Method(
                            typeof(InputController), nameof(InputController.IsKeyDown),
                            new[] { typeof(string), typeof(string), typeof(bool) })))
                    .ThrowIfNotMatch($"Back input check not found in {originalMethod}");

                int callPosition = matcher.Pos + 3;
                matcher.Advance(4).MatchStartForward(
                    new CodeMatch(OpCodes.Ldstr, "Back"),
                    new CodeMatch(OpCodes.Ldstr, "UI"),
                    new CodeMatch(OpCodes.Ldc_I4_0),
                    new CodeMatch(OpCodes.Callvirt, AccessTools.Method(
                        typeof(InputController), nameof(InputController.IsKeyDown),
                        new[] { typeof(string), typeof(string), typeof(bool) })));
                if (matcher.IsValid)
                    throw new InvalidOperationException($"Multiple Back input checks found in {originalMethod}");

                codes[callPosition].opcode = OpCodes.Call;
                codes[callPosition].operand = AccessTools.Method(typeof(BackMenuInput), nameof(IsPrimaryBackDown));
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError(ex, $"Error patching Back input in {originalMethod}");
            }
            return codes;
        }

        private static bool IsPrimaryBackDown(InputController input, string keyId, string layout, bool raw)
        {
            bool backDown = input.IsKeyDown(keyId, layout, raw);
            if (!backDown) return false;

            try
            {
                var bind = input.GetKey(keyId).Bind1;
                bool anyDown = false;
                foreach (var key in bind)
                {
                    if ((key == KeyCode.None) || (!InputHelper.GetKey(key))) return false;
                    anyDown |= InputHelper.GetKeyDown(key);
                }
                return anyDown;
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError(ex, "Error checking primary Back binding");
                return backDown;
            }
        }
    }
}
