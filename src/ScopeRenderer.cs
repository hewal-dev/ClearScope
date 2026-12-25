using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace ClearScope
{
    /// <summary>
    /// Bild-im-Bild-Zielfernrohr.
    ///
    /// - Eine eigene Kamera rendert nur waehrend des Zielens (sonst deaktiviert) mit engem FOV in
    ///   eine quadratische RenderTexture in Kreisgroesse (max. MaxRtSize Pixel Kantenlaenge).
    /// - Die Hauptkamera bleibt beim Normal-FOV (Patch_ZoomGetIronSights).
    /// - Im OnGUI wird die RenderTexture als Kreis (GL-Dreiecksfaecher) gezeichnet und darueber das
    ///   Vanilla-Overlay (sniper_zoom_overlay), bei dem alles ausserhalb des Sichtkreises plus eines
    ///   schmalen Rings transparent gemacht wurde. Groesse/Lage wie Vanilla (Hoehe 95 %).
    ///
    /// Leistung: zusaetzliche Kamera nur beim Zielen; enges FOV -> wenig sichtbare Objekte;
    /// kein HBAO/NGSS/DLSS/FSR/MSAA auf der Zusatzkamera; Textur nach 5 s ohne Zielen freigegeben.
    /// </summary>
    public static class ScopeRenderer
    {
        const int MaxRtSize = 1024;
        const float OverlayHeightFraction = 0.95f;   // Vanilla: Screen.height * 0.95
        const int CircleSegments = 96;

        /// <summary>Frame des letzten Zeichnens und gleichwertiges Vollbild-FOV (fuer Mausempfindlichkeit).</summary>
        public static int LastDrawFrame = -100;
        public static float EquivalentFov = 65f;

        static ScopeCamera scopeCam;
        static bool diagLogged;
        static Material circleMat;
        static bool matFailed;
        static readonly Dictionary<Texture2D, ProcessedOverlay> overlays = new Dictionary<Texture2D, ProcessedOverlay>();

        class ProcessedOverlay
        {
            public Texture2D Tex;          // nur Sichtkreis + Ring, Rest transparent
            public float HoleRadiusPx;     // Radius des Sichtkreises in Texturpixeln
        }

        /// <summary>Overlay vorab aufbereiten (einmalig je Textur).</summary>
        public static void Preload(Texture2D overlay)
        {
            GetOverlay(overlay);
        }

        /// <summary>
        /// Zusatzkamera fuer diesen Frame anfordern. Vor dem Rendern aufgerufen (Zielbeginn), ist das
        /// Bild noch im selben Frame da. false = nicht moeglich.
        /// </summary>
        public static bool Prepare(EntityPlayerLocal player, ItemActionZoom.ItemActionDataZoom data, ScopeState state)
        {
            ProcessedOverlay ov;
            RenderTexture rt;
            return Prepare(player, data, state, out ov, out rt);
        }

        static bool Prepare(EntityPlayerLocal player, ItemActionZoom.ItemActionDataZoom data, ScopeState state,
                            out ProcessedOverlay ov, out RenderTexture rt)
        {
            ov = null;
            rt = null;
            Camera main = player.playerCamera;
            if (main == null || matFailed)
                return false;

            ov = GetOverlay(data.ZoomOverlay);
            if (ov == null)
                return false;

            float radius = ov.HoleRadiusPx * Screen.height * OverlayHeightFraction / ov.Tex.height;

            // Kamera-FOV fuer echte Vergroesserung relativ zur Normalsicht:
            // tan(fovS/2) = (Durchmesser/Bildschirmhoehe) * tan(Basis/2) / Faktor
            float baseFov = player.GetCameraFOV();
            if (baseFov <= 1f) baseFov = main.fieldOfView;
            float tanBase = Mathf.Tan(baseFov * 0.5f * Mathf.Deg2Rad);
            float fovScope = 2f * Mathf.Atan(2f * radius / Screen.height * tanBase / state.CurMag) * Mathf.Rad2Deg;
            LastDrawFrame = Time.frameCount;
            EquivalentFov = 2f * Mathf.Atan(tanBase / state.CurMag) * Mathf.Rad2Deg;

            if (scopeCam == null || !scopeCam.IsFor(main))
            {
                if (scopeCam != null)
                    UnityEngine.Object.Destroy(scopeCam.gameObject);
                scopeCam = ScopeCamera.Create(main);
                if (scopeCam == null)
                    return false;
            }
            int size = Mathf.Clamp(Mathf.RoundToInt(radius * 2f), 64, MaxRtSize);
            rt = scopeCam.Request(size, fovScope);
            return true;
        }

        /// <summary>Zeichnet das Zielfernrohr. false = nicht moeglich, Aufrufer nutzt Rueckfall.</summary>
        public static bool Draw(EntityPlayerLocal player, ItemActionZoom.ItemActionDataZoom data, ScopeState state)
        {
            ProcessedOverlay ov;
            RenderTexture rt;
            if (!Prepare(player, data, state, out ov, out rt))
                return false;

            float texH = Screen.height * OverlayHeightFraction;
            float scale = texH / ov.Tex.height;
            float texW = ov.Tex.width * scale;
            float radius = ov.HoleRadiusPx * scale;
            Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

            if (Event.current == null || Event.current.type != EventType.Repaint)
                return true;
            if (rt == null || !scopeCam.HasRendered)
            {
                // erstes Bild noch nicht fertig: nur das Overlay (Fadenkreuz) zeigen
                Graphics.DrawTexture(new Rect(center.x - texW * 0.5f, center.y - texH * 0.5f, texW, texH), ov.Tex);
                return true;
            }

            if (!DrawCircle(rt, center, radius + 1f))
                return false;
            Graphics.DrawTexture(new Rect(center.x - texW * 0.5f, center.y - texH * 0.5f, texW, texH), ov.Tex);
            return true;
        }

        static bool DrawCircle(Texture tex, Vector2 c, float r)
        {
            if (circleMat == null)
            {
                // Hidden/BlitCopy: deckend (ignoriert Alpha der RenderTexture), immer im Build enthalten
                Shader sh = Shader.Find("Hidden/BlitCopy");
                if (sh == null) sh = Shader.Find("UI/Default");
                if (sh == null) sh = Shader.Find("Sprites/Default");
                if (sh == null) sh = Shader.Find("Unlit/Texture");
                if (sh == null)
                {
                    matFailed = true;
                    Log.Error("[ClearScope] Kein passender Shader gefunden - Rueckfall auf Vollbild-Zoom");
                    return false;
                }
                circleMat = new Material(sh) { hideFlags = HideFlags.HideAndDontSave };
                Log.Out("[ClearScope] Kreis-Shader: " + sh.name);
            }

            // Im linearen Farbraum zeichnet IMGUI ohne sRGB-Umwandlung beim Schreiben; die
            // RenderTexture liefert beim Lesen aber lineare Werte -> Bild waere zu dunkel.
            bool linear = QualitySettings.activeColorSpace == ColorSpace.Linear;
            bool prevSrgb = GL.sRGBWrite;
            if (!diagLogged)
            {
                diagLogged = true;
                Log.Out("[ClearScope] Farbraum " + QualitySettings.activeColorSpace + ", sRGBWrite vorher " + prevSrgb +
                        ", RT sRGB " + ((tex as RenderTexture) != null && ((RenderTexture)tex).sRGB));
            }
            if (linear)
                GL.sRGBWrite = true;

            circleMat.mainTexture = tex;
            circleMat.SetPass(0);
            GL.PushMatrix();
            GL.LoadPixelMatrix(0f, Screen.width, Screen.height, 0f);   // Ursprung oben links wie OnGUI
            GL.Begin(GL.TRIANGLES);
            GL.Color(Color.white);
            float step = Mathf.PI * 2f / CircleSegments;
            for (int i = 0; i < CircleSegments; i++)
            {
                float a0 = i * step, a1 = (i + 1) * step;
                float c0 = Mathf.Cos(a0), s0 = Mathf.Sin(a0), c1 = Mathf.Cos(a1), s1 = Mathf.Sin(a1);
                // Bildschirm-y waechst nach unten, Textur-v nach oben
                GL.TexCoord2(0.5f, 0.5f); GL.Vertex3(c.x, c.y, 0f);
                GL.TexCoord2(0.5f + 0.5f * c0, 0.5f - 0.5f * s0); GL.Vertex3(c.x + r * c0, c.y + r * s0, 0f);
                GL.TexCoord2(0.5f + 0.5f * c1, 0.5f - 0.5f * s1); GL.Vertex3(c.x + r * c1, c.y + r * s1, 0f);
            }
            GL.End();
            GL.PopMatrix();
            if (linear)
                GL.sRGBWrite = prevSrgb;
            return true;
        }

        /// <summary>
        /// Vanilla-Overlay einmalig lesbar kopieren und alles ausserhalb des Sichtkreises (+ Ring)
        /// transparent machen. Sichtkreis-Rand: erstes deckendes Pixel auf der Diagonalen ab der Mitte
        /// (Diagonale, weil Fadenkreuzlinien waagrecht/senkrecht liegen).
        /// </summary>
        static ProcessedOverlay GetOverlay(Texture2D src)
        {
            ProcessedOverlay ov;
            if (overlays.TryGetValue(src, out ov))
                return ov;
            ov = null;
            try
            {
                int w = src.width, h = src.height;
                RenderTexture tmp = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
                Graphics.Blit(src, tmp);
                RenderTexture prev = RenderTexture.active;
                RenderTexture.active = tmp;
                Texture2D copy = new Texture2D(w, h, TextureFormat.RGBA32, false);
                copy.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                RenderTexture.active = prev;
                RenderTexture.ReleaseTemporary(tmp);

                Color32[] px = copy.GetPixels32();
                float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
                float maxR = Mathf.Min(w, h) * 0.5f;
                float hole = maxR * 0.95f;
                for (float d = 4f; d < maxR; d += 1f)
                {
                    int x = Mathf.RoundToInt(cx + d * 0.70710678f), y = Mathf.RoundToInt(cy + d * 0.70710678f);
                    if (x < 0 || y < 0 || x >= w || y >= h) break;
                    if (px[y * w + x].a > 127) { hole = d; break; }
                }
                float ring = Mathf.Max(3f, h * 0.012f);
                float cut = hole + ring;
                float cut2 = cut * cut;
                for (int y = 0; y < h; y++)
                {
                    float dy = y - cy;
                    for (int x = 0; x < w; x++)
                    {
                        float dx = x - cx;
                        if (dx * dx + dy * dy > cut2)
                            px[y * w + x] = new Color32(0, 0, 0, 0);
                    }
                }
                copy.SetPixels32(px);
                copy.wrapMode = TextureWrapMode.Clamp;
                copy.Apply(false, true);
                ov = new ProcessedOverlay { Tex = copy, HoleRadiusPx = hole };
                Log.Out("[ClearScope] Overlay " + src.name + " " + w + "x" + h + ", Sichtkreis-Radius " + hole + " px");
            }
            catch (Exception e)
            {
                Log.Error("[ClearScope] Overlay konnte nicht aufbereitet werden: " + e.Message);
            }
            overlays[src] = ov;
            return ov;
        }
    }

    /// <summary>Zusatzkamera fuer das vergroesserte Bild; folgt der Spielerkamera direkt vor dem Rendern.</summary>
    public class ScopeCamera : MonoBehaviour
    {
        const float ReleaseAfterSeconds = 5f;
        static readonly FieldInfo ppResources = AccessTools.Field(typeof(PostProcessLayer), "m_Resources");

        Camera cam;
        PostProcessVolume brightVolume;
        PostProcessProfile brightProfile;
        ColorGrading brightGrading;
        Camera main;
        RenderTexture rt;
        float fov = 30f;
        int lastRequestFrame = -100;
        float lastRequestTime;
        public bool HasRendered { get; private set; }

        public bool IsFor(Camera c) { return main != null && main == c && cam != null; }

        public static ScopeCamera Create(Camera main)
        {
            try
            {
                GameObject go = new GameObject("ClearScopeCamera");
                go.SetActive(false);
                UnityEngine.Object.DontDestroyOnLoad(go);
                ScopeCamera sc = go.AddComponent<ScopeCamera>();   // vor PostProcessLayer -> OnPreCull zuerst
                sc.main = main;
                sc.cam = go.AddComponent<Camera>();
                sc.cam.enabled = false;

                PostProcessLayer src = main.GetComponent<PostProcessLayer>();
                if (src != null && ppResources != null)
                {
                    PostProcessResources res = ppResources.GetValue(src) as PostProcessResources;
                    if (res != null)
                    {
                        PostProcessLayer dst = go.AddComponent<PostProcessLayer>();
                        dst.Init(res);
                        dst.volumeLayer = src.volumeLayer;
                        dst.volumeTrigger = main.transform;
                        dst.stopNaNPropagation = src.stopNaNPropagation;
                        dst.antialiasingMode = PostProcessLayer.Antialiasing.None;
                        dst.fog = src.fog;
                        sc.SetupBrightnessVolume(dst, src.volumeLayer);
                    }
                }
                go.SetActive(true);
                Log.Out("[ClearScope] Zielfernrohr-Kamera erstellt (Nachbearbeitung: " + (go.GetComponent<PostProcessLayer>() != null ? "ja" : "nein") + ")");
                return sc;
            }
            catch (Exception e)
            {
                Log.Error("[ClearScope] Zielfernrohr-Kamera konnte nicht erstellt werden: " + e);
                return null;
            }
        }

        /// <summary>Pro Frame waehrend des Zielens aufrufen. Liefert die Textur des letzten Bildes.</summary>
        public RenderTexture Request(int size, float fovDeg)
        {
            fov = fovDeg;
            lastRequestFrame = Time.frameCount;
            lastRequestTime = Time.unscaledTime;
            if (rt == null || rt.width != size)
            {
                ReleaseRt();
                rt = new RenderTexture(size, size, 24, RenderTextureFormat.Default, RenderTextureReadWrite.Default)
                {
                    name = "ClearScopeRT",
                    antiAliasing = 1,
                    useMipMap = false
                };
                rt.Create();
                HasRendered = false;
            }
            if (!cam.enabled)
            {
                HasRendered = false;
                cam.enabled = true;
            }
            return rt;
        }

        void Update()
        {
            if (main == null)
            {
                Destroy(gameObject);
                return;
            }
            if (cam.enabled && Time.frameCount - lastRequestFrame > 1)
                cam.enabled = false;
            if (!cam.enabled && rt != null && Time.unscaledTime - lastRequestTime > ReleaseAfterSeconds)
                ReleaseRt();
        }

        void OnPreCull()
        {
            if (main == null || rt == null)
                return;
            // Einstellungen + Position der Spielerkamera uebernehmen (nach allen LateUpdates).
            cam.CopyFrom(main);
            cam.targetTexture = rt;
            cam.rect = new Rect(0f, 0f, 1f, 1f);
            cam.aspect = 1f;
            cam.fieldOfView = fov;
            cam.cullingMask = main.cullingMask & ~(1 << 10);   // Waffenmodell (Layer 10) nie im Bild
            cam.depth = main.depth - 1f;
            cam.allowMSAA = false;
            cam.allowDynamicResolution = false;
        }

        void OnPostRender()
        {
            HasRendered = true;
        }

        void ReleaseRt()
        {
            if (rt == null) return;
            if (cam != null) cam.targetTexture = null;
            rt.Release();
            Destroy(rt);
            rt = null;
            HasRendered = false;
        }

        /// <summary>
        /// Eigenes globales Volume auf einer Ebene, die nur diese Kamera auswertet (nicht in der
        /// volumeLayer der Spielerkamera): ColorGrading.postExposure = Settings.BrightnessEv.
        /// </summary>
        void SetupBrightnessVolume(PostProcessLayer layer, LayerMask mainMask)
        {
            int free = -1;
            for (int l = 31; l >= 8; l--)
                if ((mainMask.value & (1 << l)) == 0) { free = l; break; }
            if (free < 0)
            {
                Log.Warning("[ClearScope] Keine freie Ebene fuer Helligkeitsregler");
                return;
            }
            GameObject vgo = new GameObject("ClearScopeBrightness");
            vgo.layer = free;
            vgo.transform.SetParent(transform, false);
            brightProfile = ScriptableObject.CreateInstance<PostProcessProfile>();
            brightGrading = brightProfile.AddSettings<ColorGrading>();
            brightVolume = vgo.AddComponent<PostProcessVolume>();
            brightVolume.isGlobal = true;
            brightVolume.priority = 10000f;
            brightVolume.sharedProfile = brightProfile;
            layer.volumeLayer = mainMask.value | (1 << free);
            ApplyBrightness();
            Settings.Changed += ApplyBrightness;
        }

        void ApplyBrightness()
        {
            if (brightGrading == null || brightVolume == null)
                return;
            bool on = Mathf.Abs(Settings.BrightnessEv) > 0.001f;
            brightGrading.postExposure.Override(Settings.BrightnessEv);
            brightGrading.postExposure.overrideState = on;
            brightVolume.weight = on ? 1f : 0f;
            brightVolume.enabled = on;
        }

        void OnDestroy()
        {
            Settings.Changed -= ApplyBrightness;
            if (brightProfile != null) Destroy(brightProfile);
            ReleaseRt();
        }
    }
}
