using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace ClearScope
{
    /// <summary>
    /// Mausempfindlichkeit beim Zielen durch das Zielfernrohr.
    ///
    /// Vanilla PlayerMoveController.Update (v3.3, monodis), beim Zielen:
    ///   faktor *= Lerp(0.2, 1, (playerCamera.fieldOfView - 10) / (Constants.cDefaultCameraFieldOfView - 10))
    /// Weil ClearScope die Hauptkamera nicht mehr zoomt, entfiel diese Verlangsamung.
    /// Transpiler: genau dieses get_fieldOfView durch FovForSensitivity ersetzen (liefert beim
    /// Zielfernrohr das FOV, das Vanilla fuer dieselbe Vergroesserung haette) und das Lerp-Ergebnis
    /// zusaetzlich mit Settings.MouseFactor multiplizieren.
    /// </summary>
    [HarmonyPatch(typeof(PlayerMoveController), "Update")]
    public static class Patch_PmcUpdate_ScopeSensitivity
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> list = new List<CodeInstruction>(instructions);
            MethodInfo getFov = AccessTools.PropertyGetter(typeof(Camera), "fieldOfView");
            FieldInfo defFov = AccessTools.Field(typeof(Constants), "cDefaultCameraFieldOfView");
            MethodInfo lerp = AccessTools.Method(typeof(Mathf), "Lerp", new[] { typeof(float), typeof(float), typeof(float) });
            MethodInfo repl = AccessTools.Method(typeof(Patch_PmcUpdate_ScopeSensitivity), nameof(FovForSensitivity));
            MethodInfo scale = AccessTools.Method(typeof(Patch_PmcUpdate_ScopeSensitivity), nameof(ScaleFactor));

            int done = 0;
            for (int i = 0; i < list.Count && done == 0; i++)
            {
                if (!list[i].Calls(getFov))
                    continue;
                bool followedByDefault = false;
                for (int j = i + 1; j < list.Count && j <= i + 6; j++)
                    if (list[j].LoadsField(defFov)) { followedByDefault = true; break; }
                if (!followedByDefault)
                    continue;

                int lerpIdx = -1;
                for (int j = i + 1; j < list.Count && j <= i + 12; j++)
                    if (list[j].Calls(lerp)) { lerpIdx = j; break; }
                if (lerpIdx < 0)
                    continue;

                list[i].opcode = OpCodes.Call;
                list[i].operand = repl;
                list.Insert(lerpIdx + 1, new CodeInstruction(OpCodes.Call, scale));
                done++;
            }

            if (done == 1)
                Log.Out("[ClearScope] Mausempfindlichkeit im Zielfernrohr angepasst");
            else
                Log.Warning("[ClearScope] Stelle fuer Zoom-Mausempfindlichkeit nicht gefunden - Vanilla-Verhalten bleibt");
            return list;
        }

        static bool ScopeActive()
        {
            return Time.frameCount - ScopeRenderer.LastDrawFrame <= 2;
        }

        public static float FovForSensitivity(Camera cam)
        {
            return ScopeActive() ? ScopeRenderer.EquivalentFov : cam.fieldOfView;
        }

        public static float ScaleFactor(float factor)
        {
            return ScopeActive() ? factor * Settings.MouseFactor : factor;
        }
    }
}
