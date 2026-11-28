using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GravityShift
{
    // Per-level look: fog, ambient, recoloured surfaces and a post-processing volume (bloom, vignette, grading).
    // Bloom and chromatic aberration kick on every gravity shift; grading flashes red during the escape.
    // Post-processing is switched off on the LOW quality setting.
    public class ThemeController : MonoBehaviour
    {
        Volume volume;
        Bloom bloom;
        ColorAdjustments grading;
        ChromaticAberration aberration;
        LevelTheme theme;
        float pulse, clock;
        static MaterialPropertyBlock block;
        static Texture2D wallTexture, metalTexture;
        static bool texturesLoaded;

        public static ThemeController Create(int level, Transform levelRoot, Camera cam)
        {
            var go = new GameObject("ThemeController");
            var tc = go.AddComponent<ThemeController>();
            tc.Init(level, levelRoot, cam);
            return tc;
        }

        void Init(int level, Transform levelRoot, Camera cam)
        {
            theme = LevelTheme.Get(level);

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = theme.fog;
            RenderSettings.fogDensity = theme.fogDensity;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = theme.ambient;

            if (cam != null) cam.backgroundColor = theme.fog;
            if (GraphicsSettings.currentRenderPipeline == null)
            {
                TintLevel(levelRoot);       // built-in pipeline has no post-processing volumes; fog and tinting still apply
                return;
            }
            if (cam != null) cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(0.85f);
            bloom.intensity.Override(theme.bloom);
            bloom.scatter.Override(0.65f);
            bloom.tint.Override(Color.Lerp(Color.white, theme.accent, 0.25f));
            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.28f);
            vignette.smoothness.Override(0.6f);
            grading = profile.Add<ColorAdjustments>(true);
            grading.colorFilter.Override(theme.filter);
            grading.saturation.Override(10f);
            grading.contrast.Override(8f);
            aberration = profile.Add<ChromaticAberration>(true);
            aberration.intensity.Override(0f);

            volume = gameObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 20f;
            volume.sharedProfile = profile;

            TintLevel(levelRoot);
        }

        void Start()
        {
            if (GravityController.Instance != null) GravityController.Instance.Shifted += OnShift;
        }

        void OnDestroy()
        {
            if (GravityController.Instance != null) GravityController.Instance.Shifted -= OnShift;
        }

        void OnShift(GravityDirection d) { pulse = 1f; }

        void Update()
        {
            if (volume == null) return;
            clock += Time.deltaTime;
            pulse = Mathf.MoveTowards(pulse, 0f, Time.deltaTime * 2f);

            bool on = SettingsManager.Quality > 0;
            if (volume.enabled != on) volume.enabled = on;

            bloom.intensity.value = theme.bloom + pulse * 1.2f;
            aberration.intensity.value = pulse * 0.5f;

            bool emergency = LightingController.Instance != null && LightingController.Instance.Emergency;
            grading.colorFilter.value = emergency
                ? Color.Lerp(theme.filter, new Color(1f, 0.55f, 0.55f), 0.5f + 0.5f * Mathf.Sin(clock * 6f))
                : theme.filter;
        }

        // Wall and Metal surfaces only: Glow, Hazard, Interactive, Exit and Door keep their colours because they carry gameplay meaning.
        // Property blocks are used so the shared material assets are never modified.
        void TintLevel(Transform root)
        {
            if (root == null) return;
            if (block == null) block = new MaterialPropertyBlock();
            LoadTextures();
            foreach (var r in root.GetComponentsInChildren<Renderer>())
            {
                var m = r.sharedMaterial;
                if (m == null) continue;
                bool wall = m.name == "Wall", metal = m.name == "Metal", platform = m.name == "Platform";
                if (!wall && !metal && !platform) continue;

                Color c = ReadColor(m);
                if (!platform) c = new Color(c.r * theme.wallTint.r, c.g * theme.wallTint.g, c.b * theme.wallTint.b, c.a);
                Texture2D tex = wall ? wallTexture : metalTexture;
                if (tex != null)
                {
                    UseWorldScaleUVs(r);
                    c = new Color(Mathf.Min(1f, c.r * 1.3f), Mathf.Min(1f, c.g * 1.3f), Mathf.Min(1f, c.b * 1.3f), c.a);   // textures darken the base colour
                    SetSurface(r, c, tex);
                }
                else if (!platform) SetColor(r, c, false);
            }
        }

        static void LoadTextures()
        {
            if (texturesLoaded) return;
            texturesLoaded = true;
            wallTexture = Resources.Load<Texture2D>("Textures/PanelWall");
            metalTexture = Resources.Load<Texture2D>("Textures/PanelMetal");
        }

        // stretched cubes get a mesh whose UVs are in metres, so the panel texture is never stretched
        static void UseWorldScaleUVs(Renderer r)
        {
            var filter = r.GetComponent<MeshFilter>();
            if (filter != null && filter.sharedMesh != null && filter.sharedMesh.name == "Cube")
                filter.sharedMesh = BoxMeshFactory.Get(r.transform.lossyScale);
        }

        public static void SetSurface(Renderer r, Color c, Texture texture)
        {
            if (block == null) block = new MaterialPropertyBlock();
            block.Clear();
            block.SetColor("_BaseColor", c);
            block.SetColor("_Color", c);
            block.SetTexture("_BaseMap", texture);
            block.SetTexture("_MainTex", texture);
            r.SetPropertyBlock(block);
        }

        public static void SetColor(Renderer r, Color c, bool emissive)
        {
            if (block == null) block = new MaterialPropertyBlock();
            block.Clear();
            block.SetColor("_BaseColor", c);
            block.SetColor("_Color", c);
            if (emissive) block.SetColor("_EmissionColor", c * 1.6f);
            r.SetPropertyBlock(block);
        }

        static Color ReadColor(Material m)
        {
            if (m.HasProperty("_BaseColor")) return m.GetColor("_BaseColor");
            if (m.HasProperty("_Color")) return m.GetColor("_Color");
            return Color.white;
        }
    }
}
