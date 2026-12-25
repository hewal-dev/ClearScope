using System;
using HarmonyLib;

namespace ClearScope
{
    /// <summary>
    /// Einstiegspunkt. Zielfernrohre zeigen beim Zielen das vergroesserte Bild ohne schwarzen
    /// Rand; das HUD (Munition, Ladezustand, Lebensbalken ...) bleibt sichtbar.
    /// Zoomstufen kommen aus der eigenen Item-Eigenschaft "ClearScopeZoom" (Config/item_modifiers.xml).
    /// </summary>
    public class ClearScopeMain : IModApi
    {
        public const string HarmonyId = "de.elternvszombies.clearscope";
        public const string Version = "1.2.4";

        public void InitMod(Mod _modInstance)
        {
            try
            {
                Settings.Load();
                new Harmony(HarmonyId).PatchAll(typeof(ClearScopeMain).Assembly);
                Log.Out("[ClearScope] " + Version + " geladen - Zielfernrohr ohne schwarzen Rand aktiv");
            }
            catch (Exception e)
            {
                Log.Error("[ClearScope] Harmony-Patch fehlgeschlagen: " + e);
            }
        }
    }
}
