using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;

namespace ClearScope
{
    /// <summary>
    /// "cs" / "clearscope" beim Mitspieler direkt auf dem eigenen Rechner ausfuehren.
    ///
    /// Vanilla GUIWindowConsole.EnterCommand (V 3.5.0 b16, monodis): Als Client geht jede Eingabe per
    /// NetPackageConsoleCmdServer an den Host. ConnectionManager.ServerConsoleCommand prueft dort die
    /// Rechte und schickt Client-Befehle erst danach zur Ausfuehrung zurueck - ohne Rechte beim Host
    /// (oder ohne ClearScope auf dem Host) ist der Befehl also gesperrt.
    /// Die Einstellungen betreffen nur Bild und Maus des eigenen Rechners. Transpiler: das Ergebnis von
    /// ConnectionManager.get_IsClient wird nur fuer den ClearScope-Befehl auf false gesetzt; alle anderen
    /// Befehle laufen unveraendert ueber den Host und dessen Rechtepruefung.
    /// </summary>
    [HarmonyPatch(typeof(GUIWindowConsole), "EnterCommand")]
    public static class Patch_ConsoleEnterCommand_Local
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> list = new List<CodeInstruction>(instructions);
            MethodInfo isClient = AccessTools.PropertyGetter(typeof(ConnectionManager), "IsClient");
            MethodInfo repl = AccessTools.Method(typeof(Patch_ConsoleEnterCommand_Local), nameof(SendToHost));

            int done = 0;
            for (int i = 0; i < list.Count; i++)
            {
                if (!list[i].Calls(isClient))
                    continue;
                list.Insert(i + 1, new CodeInstruction(OpCodes.Ldarg_1));
                list.Insert(i + 2, new CodeInstruction(OpCodes.Call, repl));
                i += 2;
                done++;
            }

            if (done == 1)
                Log.Out("[ClearScope] Konsolenbefehl 'cs' ohne Host-Rechte freigegeben");
            else
                Log.Warning("[ClearScope] Konsole: " + done + " von 1 Stellen gefunden - 'cs' braucht evtl. Rechte beim Host");
            return list;
        }

        public static bool SendToHost(bool isClient, string command)
        {
            return isClient && !(SdtdConsole.Instance.GetCommand(command, false) is ConsoleCmdClearScope);
        }
    }
}
