using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace ClearScope
{
    /// <summary>Zoombereich eines Zielfernrohrs (aus der Item-Eigenschaft "ClearScopeZoom").</summary>
    public class ScopeState
    {
        public float MinMag;
        public float MaxMag;
        public float CurMag;
    }

    public static class ScopeStates
    {
        static readonly ConditionalWeakTable<ItemActionZoom.ItemActionDataZoom, ScopeState> table =
            new ConditionalWeakTable<ItemActionZoom.ItemActionDataZoom, ScopeState>();

        public static ScopeState Get(ItemActionZoom.ItemActionDataZoom data)
        {
            ScopeState s;
            return data != null && table.TryGetValue(data, out s) ? s : null;
        }

        public static void Set(ItemActionZoom.ItemActionDataZoom data, ScopeState s)
        {
            table.Remove(data);
            if (s != null)
                table.Add(data, s);
        }
    }

    /// <summary>
    /// Ersetzt ItemActionZoom.OnScreenOverlay, sobald ein Zielfernrohr-Overlay (Zoom_overlay) aktiv ist.
    ///
    /// Vanilla (v3.3, monodis): Waffenmodell auf Layer 10 verschieben und aus der Spielerkamera
    /// ausblenden, danach Overlay-Textur + 4 schwarze Flaechen ueber den ganzen Bildschirm.
    /// ClearScope: gleiche Ausblend-Logik, dann Bild-im-Bild (ScopeRenderer): nur der runde
    /// Bereich ist vergroessert, aussen normale Sicht, HUD bleibt sichtbar.
    /// Ohne Zoom_overlay (Reflexvisier, Kimme/Korn) laeuft unveraendert Vanilla.
    /// </summary>
    [HarmonyPatch(typeof(ItemActionZoom), nameof(ItemActionZoom.OnScreenOverlay))]
    public static class Patch_ZoomOnScreenOverlay
    {
        public static bool Prefix(ItemActionData _actionData)
        {
            ItemActionZoom.ItemActionDataZoom data = _actionData as ItemActionZoom.ItemActionDataZoom;
            if (data == null || data.ZoomOverlay == null)
                return true;

            EntityAlive holder = data.invData.holdingEntity;
            EntityPlayerLocal player = holder as EntityPlayerLocal;
            if (player == null)
                return false;

            // Vanilla wartet hier 0,15 s (bZoomInProgress), zoomt in der Zeit aber schon die Hauptkamera.
            // ClearScope zoomt die Hauptkamera nicht, deshalb den Sichtkreis sofort zeigen. Das Flag
            // selbst bleibt unangetastet (IsActionRunning und damit die Schusslogik wie Vanilla).
            ScopeState state = ScopeStates.Get(data);
            if (holder.AimingGun && (state != null || !data.bZoomInProgress))
            {
                if (HideWeapon(player, data) && state == null)
                    return false;

                if (state == null || !ScopeRenderer.Draw(player, data, state))
                    Reticle.Draw();   // Rueckfall: Vollbild-Zoom wie Vanilla, nur ohne schwarzen Rand

                if (!player.bFirstPersonView && player.emodel.visible)
                    player.emodel.SetVisible(false, true);
                return false;
            }

            if (!player.bFirstPersonView && !player.emodel.visible)
                player.emodel.SetVisible(true, true);
            return false;
        }

        /// <summary>Waffenmodell ausblenden (Layer 10) wie Vanilla. true = Layer wurde gerade umgestellt.</summary>
        public static bool HideWeapon(EntityPlayerLocal player, ItemActionZoom.ItemActionDataZoom data)
        {
            if (data.Scope == null || !player.playerCamera)
                return false;
            player.playerCamera.cullingMask &= -1025;
            if (player.GetModelLayer() == 10)
                return false;
            data.layerBeforeSwitch = player.GetModelLayer();
            player.SetModelLayer(10, false, Utils.ExcludeLayerZoom);
            return true;
        }
    }

    /// <summary>
    /// Zielbeginn: Waffe ausblenden und Zusatzkamera schon jetzt (vor dem Rendern) einschalten, damit
    /// das vergroesserte Bild noch im selben Frame fertig ist.
    /// </summary>
    [HarmonyPatch(typeof(ItemActionZoom), nameof(ItemActionZoom.AimingSet))]
    public static class Patch_ZoomAimingSet
    {
        public static void Postfix(ItemActionData _actionData, bool _isAiming, bool _wasAiming)
        {
            if (!_isAiming || _wasAiming)
                return;
            ItemActionZoom.ItemActionDataZoom data = _actionData as ItemActionZoom.ItemActionDataZoom;
            ScopeState state = ScopeStates.Get(data);
            if (state == null || data.ZoomOverlay == null)
                return;
            EntityPlayerLocal player = data.invData.holdingEntity as EntityPlayerLocal;
            if (player == null)
                return;
            Patch_ZoomOnScreenOverlay.HideWeapon(player, data);
            ScopeRenderer.Prepare(player, data, state);
        }
    }

    /// <summary>Sicherheitsnetz: das HUD bleibt beim Zielen immer sichtbar.</summary>
    [HarmonyPatch(typeof(ItemActionZoom), nameof(ItemActionZoom.IsHUDDisabled))]
    public static class Patch_ZoomIsHUDDisabled
    {
        public static void Postfix(ref bool __result)
        {
            __result = false;
        }
    }

    /// <summary>
    /// Hauptkamera beim Zielen mit ClearScope-Zielfernrohr NICHT zoomen.
    /// ItemClass.GetIronSights faellt bei 0 auf EntityAlive.GetCameraFOV() (Normal-FOV) zurueck.
    /// </summary>
    [HarmonyPatch(typeof(ItemActionZoom), nameof(ItemActionZoom.GetIronSights))]
    public static class Patch_ZoomGetIronSights
    {
        public static bool Prefix(ItemActionData _actionData, ref float _fov)
        {
            ItemActionZoom.ItemActionDataZoom data = _actionData as ItemActionZoom.ItemActionDataZoom;
            if (data == null || data.ZoomOverlay == null || ScopeStates.Get(data) == null)
                return true;
            _fov = 0f;
            return false;
        }
    }

    /// <summary>
    /// Mausrad aendert nur die Vergroesserung im Kreis (Vanilla setzte das FOV der Hauptkamera).
    /// Vanilla-Richtung: positives Rad = naeher heran.
    /// </summary>
    [HarmonyPatch(typeof(ItemActionZoom), nameof(ItemActionZoom.ConsumeScrollWheel))]
    public static class Patch_ZoomConsumeScrollWheel
    {
        public static bool Prefix(ItemActionData _actionData, float _scrollWheelInput, ref bool __result)
        {
            ItemActionZoom.ItemActionDataZoom data = _actionData as ItemActionZoom.ItemActionDataZoom;
            ScopeState state = ScopeStates.Get(data);
            if (state == null || data.ZoomOverlay == null || _scrollWheelInput == 0f)
                return true;
            if (data.invData.holdingEntity == null || !data.invData.holdingEntity.AimingGun)
                return true;

            if (!data.bZoomInProgress && state.MaxMag > state.MinMag)
            {
                float step = Mathf.Clamp(_scrollWheelInput, -0.4f, 0.4f) * 2.5f;   // max. Faktor 2 je Ereignis
                state.CurMag = Mathf.Clamp(state.CurMag * Mathf.Pow(2f, step), state.MinMag, state.MaxMag);
            }
            __result = true;
            return false;
        }
    }

    /// <summary>
    /// Liest "ClearScopeZoom" aus den item_property_overrides:
    ///   "2"   -> fest 2x       "4,8" -> 4x beim Anlegen, per Mausrad bis 8x
    /// </summary>
    [HarmonyPatch(typeof(ItemActionZoom), nameof(ItemActionZoom.OnModificationsChanged))]
    public static class Patch_ZoomOnModificationsChanged
    {
        public const string PropName = "ClearScopeZoom";

        public static void Postfix(ItemActionData _data)
        {
            ItemActionZoom.ItemActionDataZoom data = _data as ItemActionZoom.ItemActionDataZoom;
            if (data == null || data.invData == null || data.invData.itemValue == null)
                return;

            string spec = data.invData.itemValue.GetPropertyOverride(PropName, "");
            if (string.IsNullOrEmpty(spec))
            {
                ScopeStates.Set(data, null);
                return;
            }

            float minMag, maxMag;
            if (!TryParse(spec, out minMag, out maxMag))
            {
                Log.Warning("[ClearScope] Ungueltiger Wert fuer " + PropName + ": '" + spec + "'");
                ScopeStates.Set(data, null);
                return;
            }

            ScopeStates.Set(data, new ScopeState { MinMag = minMag, MaxMag = maxMag, CurMag = minMag });

            // Overlay schon beim Ausruesten aufbereiten, sonst ruckelt das erste Zielen.
            if (data.ZoomOverlay != null && data.invData.holdingEntity is EntityPlayerLocal)
                ScopeRenderer.Preload(data.ZoomOverlay);
        }

        public static bool TryParse(string spec, out float minMag, out float maxMag)
        {
            minMag = maxMag = 0f;
            string[] parts = spec.Split(',');
            if (parts.Length < 1 || parts.Length > 2)
                return false;
            if (!float.TryParse(parts[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out minMag))
                return false;
            maxMag = minMag;
            if (parts.Length == 2 &&
                !float.TryParse(parts[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out maxMag))
                return false;
            return minMag >= 1f && maxMag >= minMag;
        }
    }

    /// <summary>
    /// Rueckfall-Fadenkreuz (nur wenn die XML-Eigenschaft fehlt, z. B. Server ohne ClearScope).
    /// </summary>
    public static class Reticle
    {
        static readonly Color Line = new Color(0f, 0f, 0f, 0.9f);
        static readonly Color Halo = new Color(1f, 1f, 1f, 0.35f);
        static readonly Color Dot = new Color(0.9f, 0.1f, 0.1f, 0.95f);

        public static void Draw()
        {
            float h = Screen.height;
            float cx = Screen.width * 0.5f;
            float cy = h * 0.5f;
            float t = Mathf.Max(1f, Mathf.Round(h / 540f));
            float gap = Mathf.Round(h * 0.012f);
            float len = Mathf.Round(h * 0.06f);
            float halo = Mathf.Max(1f, Mathf.Round(t * 0.5f));

            Arm(cx - t * 0.5f, cy - gap - len, t, len, halo);
            Arm(cx - t * 0.5f, cy + gap, t, len, halo);
            Arm(cx - gap - len, cy - t * 0.5f, len, t, halo);
            Arm(cx + gap, cy - t * 0.5f, len, t, halo);

            float d = Mathf.Max(2f, t * 1.5f);
            Fill(new Rect(cx - d * 0.5f - halo, cy - d * 0.5f - halo, d + 2 * halo, d + 2 * halo), Halo);
            Fill(new Rect(cx - d * 0.5f, cy - d * 0.5f, d, d), Dot);
        }

        static void Arm(float x, float y, float w, float hgt, float halo)
        {
            Fill(new Rect(x - halo, y - halo, w + 2 * halo, hgt + 2 * halo), Halo);
            Fill(new Rect(x, y, w, hgt), Line);
        }

        static void Fill(Rect r, Color c)
        {
            GUIUtils.DrawFilledRect(r, c, false, c);
        }
    }
}
