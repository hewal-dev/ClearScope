using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace ClearScope
{
    /// <summary>
    /// Einstellungen, im Spiel per Konsole aenderbar (Befehl "clearscope" / "cs"), gespeichert unter
    /// &lt;Benutzerdaten&gt;/ClearScope.cfg (ausserhalb des Mod-Ordners, damit Updates sie nicht loeschen).
    /// </summary>
    public static class Settings
    {
        /// <summary>Zusaetzliche Belichtung im Zoombereich in Blendenstufen (EV). 0 = wie Hauptbild.</summary>
        public static float BrightnessEv = 0f;
        /// <summary>Faktor auf die Vanilla-Zoom-Mausempfindlichkeit. 1 = wie Vanilla, kleiner = ruhiger.</summary>
        public static float MouseFactor = 1f;
        public const float MouseMin = 0.01f;
        public const float MouseMax = 3f;

        public static event Action Changed;

        static string FilePath
        {
            get { return Path.Combine(GameIO.GetUserGameDataDir(), "ClearScope.cfg"); }
        }

        public static void Load()
        {
            try
            {
                string p = FilePath;
                if (!File.Exists(p))
                    return;
                foreach (string raw in File.ReadAllLines(p))
                {
                    string line = raw.Trim();
                    int eq = line.IndexOf('=');
                    if (line.StartsWith("#") || eq <= 0)
                        continue;
                    string key = line.Substring(0, eq).Trim().ToLowerInvariant();
                    float v;
                    if (!float.TryParse(line.Substring(eq + 1).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v))
                        continue;
                    if (key == "bright" || key == "helligkeit") BrightnessEv = Clamp(v, -3f, 3f);
                    else if (key == "mouse" || key == "maus") MouseFactor = Clamp(v, MouseMin, MouseMax);
                }
            }
            catch (Exception e)
            {
                Log.Warning("[ClearScope] Einstellungen nicht lesbar: " + e.Message);
            }
        }

        public static void Save()
        {
            try
            {
                File.WriteAllLines(FilePath, new[]
                {
                    "# ClearScope - Einstellungen (Konsole: clearscope bzw. cs)",
                    "bright=" + BrightnessEv.ToString("0.##", CultureInfo.InvariantCulture),
                    "mouse=" + MouseFactor.ToString("0.###", CultureInfo.InvariantCulture)
                });
            }
            catch (Exception e)
            {
                Log.Warning("[ClearScope] Einstellungen nicht speicherbar: " + e.Message);
            }
            if (Changed != null) Changed();
        }

        public static float Clamp(float v, float min, float max)
        {
            return v < min ? min : (v > max ? max : v);
        }
    }

    /// <summary>
    /// Konsole (F1), Befehl "clearscope" oder kurz "cs":
    ///   cs               -> aktuelle Werte
    ///   cs bright 0.5    -> Zoombereich heller (-3 .. 3, 0 = wie aussen)
    ///   cs mouse 0.7     -> Maus im Zoom ruhiger (0.01 .. 3, 1 = wie Vanilla)
    /// </summary>
    public class ConsoleCmdClearScope : ConsoleCmdAbstract
    {
        public override string[] getCommands() { return new[] { "clearscope", "cs" }; }

        public override string getDescription() { return "Klares Zielfernrohr: Helligkeit (bright) und Mausempfindlichkeit (mouse) im Zoombereich"; }

        public override string getHelp()
        {
            return "clearscope / cs              - aktuelle Werte anzeigen\n" +
                   "clearscope / cs bright <EV>  - Helligkeit im Zoombereich, z. B. 0.5 (heller) oder -0.5 (dunkler); 0 = wie aussen\n" +
                   "clearscope / cs mouse <f>    - Mausempfindlichkeit im Zoom, z. B. 0.7 (ruhiger); 1 = wie Vanilla, Bereich 0.01 bis 3";
        }

        public override bool IsExecuteOnClient { get { return true; } }

        /// <summary>1000 = jeder Spieler (wie Vanilla-Clientbefehle); siehe auch ConsoleAccess.cs.</summary>
        public override int DefaultPermissionLevel { get { return 1000; } }

        public override bool AllowedInMainMenu { get { return true; } }

        public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
        {
            if (_params.Count >= 2)
            {
                float v;
                if (!float.TryParse(_params[1].Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out v))
                {
                    SdtdConsole.Instance.Output("Ungueltige Zahl: " + _params[1]);
                    return;
                }
                string what = _params[0].ToLowerInvariant();
                if (what == "bright")
                    Settings.BrightnessEv = Settings.Clamp(v, -3f, 3f);
                else if (what == "mouse")
                    Settings.MouseFactor = Settings.Clamp(v, Settings.MouseMin, Settings.MouseMax);
                else
                {
                    SdtdConsole.Instance.Output(getHelp());
                    return;
                }
                Settings.Save();
            }
            else if (_params.Count == 1)
            {
                SdtdConsole.Instance.Output(getHelp());
                return;
            }
            SdtdConsole.Instance.Output(string.Format(CultureInfo.InvariantCulture,
                "ClearScope: bright = {0:0.##}  mouse = {1:0.###}", Settings.BrightnessEv, Settings.MouseFactor));
        }
    }
}
