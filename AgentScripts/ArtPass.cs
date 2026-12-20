using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class ArtPass
{
    const string Art = "Assets/BaksoArt/";
    static readonly List<string> Log = new List<string>();

    static Texture2D Tex(string fam) => AssetDatabase.LoadAssetAtPath<Texture2D>(Art + "Textures/T_" + fam + ".png");

    struct Recipe { public string tex; public float tiling, detail, smooth, metal; }

    // material name -> texture family + params
    static readonly Dictionary<string, Recipe> Recipes = new Dictionary<string, Recipe>
    {
        // ---- Bakso (gerobak, makanan, properti) ----
        { "Bakso 646778", new Recipe { tex = "Asphalt",  tiling = 0.22f, detail = 0.90f, smooth = 0.30f } },
        { "Bakso FFEFD0", new Recipe { tex = "Plaster",  tiling = 0.50f, detail = 0.45f, smooth = 0.16f } },
        { "Bakso E43D29", new Recipe { tex = "Fabric",   tiling = 0.55f, detail = 0.50f, smooth = 0.14f } },
        { "Bakso 168C91", new Recipe { tex = "Plaster",  tiling = 0.60f, detail = 0.50f, smooth = 0.24f } },
        { "Bakso FAD496", new Recipe { tex = "Plaster",  tiling = 0.90f, detail = 0.18f, smooth = 0.36f } },
        { "Bakso FFBB14", new Recipe { tex = "Plaster",  tiling = 0.50f, detail = 0.40f, smooth = 0.20f } },
        { "Bakso 253448", new Recipe { tex = "Concrete", tiling = 0.60f, detail = 0.40f, smooth = 0.28f } },
        { "Bakso 985137", new Recipe { tex = "Wood",     tiling = 0.50f, detail = 0.55f, smooth = 0.22f } },
        { "Bakso B84730", new Recipe { tex = "Wood",     tiling = 0.50f, detail = 0.50f, smooth = 0.22f } },
        { "Bakso 48955B", new Recipe { tex = "Plaster",  tiling = 0.80f, detail = 0.25f, smooth = 0.30f } },
        { "Bakso F7BF70", new Recipe { tex = "Plaster",  tiling = 0.90f, detail = 0.16f, smooth = 0.42f } },
        { "Bakso E66B10", new Recipe { tex = "Plaster",  tiling = 0.80f, detail = 0.28f, smooth = 0.32f } },
        { "Bakso B45821", new Recipe { tex = "None",     tiling = 1.00f, detail = 0.00f, smooth = 0.80f } },
        { "Bakso B5C8CF", new Recipe { tex = "Concrete", tiling = 0.80f, detail = 0.15f, smooth = 0.55f, metal = 0.70f } },
        { "Bakso 73C9BF", new Recipe { tex = "Plaster",  tiling = 0.50f, detail = 0.45f, smooth = 0.22f } },
        { "Bakso FFDC92", new Recipe { tex = "Plaster",  tiling = 0.50f, detail = 0.45f, smooth = 0.18f } },
        { "Bakso 89B5DC", new Recipe { tex = "Plaster",  tiling = 0.50f, detail = 0.45f, smooth = 0.22f } },
        { "Bakso F48771", new Recipe { tex = "Plaster",  tiling = 0.50f, detail = 0.45f, smooth = 0.20f } },
        { "Bakso FFB25E", new Recipe { tex = "Fabric",   tiling = 0.55f, detail = 0.50f, smooth = 0.14f } },
        { "Bakso DCC7AB", new Recipe { tex = "Concrete", tiling = 0.50f, detail = 0.50f, smooth = 0.20f } },
        { "Bakso D88C5D", new Recipe { tex = "Plaster",  tiling = 0.60f, detail = 0.35f, smooth = 0.28f } },
        // ---- Rute (lingkungan rute) ----
        { "Rute FFEFD4", new Recipe { tex = "Fabric",   tiling = 0.50f, detail = 0.50f, smooth = 0.13f } },
        { "Rute 87442C", new Recipe { tex = "Wood",     tiling = 0.42f, detail = 0.85f, smooth = 0.18f } },
        { "Rute 202339", new Recipe { tex = "Wood",     tiling = 0.42f, detail = 0.55f, smooth = 0.20f } },
        { "Rute 206150", new Recipe { tex = "Fabric",   tiling = 0.70f, detail = 0.35f, smooth = 0.08f } },
        { "Rute 58A340", new Recipe { tex = "Fabric",   tiling = 0.70f, detail = 0.40f, smooth = 0.08f } },
        { "Rute 87B727", new Recipe { tex = "Plaster",  tiling = 1.00f, detail = 0.12f, smooth = 0.42f } },
        { "Rute FF8121", new Recipe { tex = "Plaster",  tiling = 1.00f, detail = 0.12f, smooth = 0.42f } },
        { "Rute D32629", new Recipe { tex = "Plaster",  tiling = 1.00f, detail = 0.12f, smooth = 0.42f } },
        { "Rute E8AD63", new Recipe { tex = "Wood",     tiling = 0.55f, detail = 0.60f, smooth = 0.20f } },
        { "Rute FFBB15", new Recipe { tex = "Plaster",  tiling = 0.60f, detail = 0.40f, smooth = 0.22f } },
        { "Rute 13787C", new Recipe { tex = "Fabric",   tiling = 0.60f, detail = 0.55f, smooth = 0.12f } },
        { "Rute E65B3B", new Recipe { tex = "Fabric",   tiling = 0.60f, detail = 0.55f, smooth = 0.12f } },
        { "Rute E6961A", new Recipe { tex = "Fabric",   tiling = 0.60f, detail = 0.55f, smooth = 0.12f } },
        { "Rute 6543A7", new Recipe { tex = "Fabric",   tiling = 0.60f, detail = 0.55f, smooth = 0.12f } },
        { "Rute B0C3D1", new Recipe { tex = "Concrete", tiling = 0.45f, detail = 0.60f, smooth = 0.22f } },
        { "Rute 295066", new Recipe { tex = "Plaster",  tiling = 0.50f, detail = 0.10f, smooth = 0.80f, metal = 0.15f } },
        { "Rute 46CACA", new Recipe { tex = "None",     tiling = 1.00f, detail = 0.00f, smooth = 0.93f, metal = 0.10f } },
        { "Rute C37848", new Recipe { tex = "Plaster",  tiling = 1.00f, detail = 0.08f, smooth = 0.32f } },
        { "Rute DE3437", new Recipe { tex = "Fabric",   tiling = 0.70f, detail = 0.45f, smooth = 0.20f } },
        { "Rute 59606A", new Recipe { tex = "Concrete", tiling = 0.22f, detail = 0.85f, smooth = 0.18f } },
        { "Rute 687267", new Recipe { tex = "Concrete", tiling = 0.22f, detail = 0.85f, smooth = 0.18f } },
        { "Rute 39756C", new Recipe { tex = "Concrete", tiling = 0.12f, detail = 0.60f, smooth = 0.12f } },
        { "Rute 7EAF51", new Recipe { tex = "Fabric",   tiling = 0.50f, detail = 0.45f, smooth = 0.08f } },
        { "Rute BB9064", new Recipe { tex = "Concrete", tiling = 0.30f, detail = 0.70f, smooth = 0.14f } },
        // ---- Chaos (karakter, motor, ayam) ----
        { "Chaos 202339", new Recipe { tex = "Fabric",   tiling = 0.80f, detail = 0.30f, smooth = 0.24f } },
        { "Chaos 574952", new Recipe { tex = "Concrete", tiling = 1.20f, detail = 0.80f, smooth = 0.18f } },
        { "Chaos C37848", new Recipe { tex = "Plaster",  tiling = 1.00f, detail = 0.06f, smooth = 0.36f } },
        { "Chaos DA3279", new Recipe { tex = "Fabric",   tiling = 0.80f, detail = 0.30f, smooth = 0.42f } },
        { "Chaos FFEFD4", new Recipe { tex = "Fabric",   tiling = 0.80f, detail = 0.25f, smooth = 0.30f } },
        { "Chaos B0C3D1", new Recipe { tex = "Concrete", tiling = 0.90f, detail = 0.12f, smooth = 0.62f, metal = 0.75f } },
        { "Chaos FFBB15", new Recipe { tex = "Fabric",   tiling = 0.70f, detail = 0.45f, smooth = 0.16f } },
        { "Chaos DE3437", new Recipe { tex = "Fabric",   tiling = 0.70f, detail = 0.35f, smooth = 0.30f } },
        { "Chaos 13787C", new Recipe { tex = "Fabric",   tiling = 0.80f, detail = 0.45f, smooth = 0.14f } },
        { "Chaos 201C26", new Recipe { tex = "Fabric",   tiling = 0.80f, detail = 0.25f, smooth = 0.12f } },
        { "Chaos AA9081", new Recipe { tex = "Concrete", tiling = 0.60f, detail = 0.50f, smooth = 0.18f } },
        { "Chaos 88DD37", new Recipe { tex = "Plaster",  tiling = 0.70f, detail = 0.10f, smooth = 0.65f } },
        { "Chaos 783C94", new Recipe { tex = "Fabric",   tiling = 0.80f, detail = 0.50f, smooth = 0.14f } },
        { "Chaos FF9100", new Recipe { tex = "Plaster",  tiling = 0.70f, detail = 0.20f, smooth = 0.45f } },
    };

    static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out var c);
        return c;
    }

    static Material CreateVariant(string name, Color baseCol, string texFam, float tiling, float detail, float smooth, float metal, Color emission)
    {
        string path = Art + "Materials/" + name + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!mat)
        {
            mat = new Material(Shader.Find("Bakso/TriplanarLit")) { name = name };
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.shader = Shader.Find("Bakso/TriplanarLit");
        mat.SetColor("_BaseColor", baseCol);
        mat.SetTexture("_BaseMap", texFam == "None" ? null : Tex(texFam));
        mat.SetFloat("_Tiling", tiling);
        mat.SetFloat("_DetailStrength", detail);
        mat.SetFloat("_Smoothness", smooth);
        mat.SetFloat("_Metallic", metal);
        mat.SetColor("_EmissionColor", emission);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Dictionary<string, Material> BuildVariants()
    {
        Directory.CreateDirectory(Art + "Materials");
        var d = new Dictionary<string, Material>();
        Color black = new Color(0, 0, 0, 1);
        d["Bola lampu"] = CreateVariant("Art Bola Lampu", Hex("FFF1D6"), "Fabric", 0.8f, 0.15f, 0.50f, 0f, new Color(1.0f, 0.62f, 0.28f) * 3.4f);
        d["Lampion kuning"] = CreateVariant("Art Lampion Kuning", Hex("FFC24B"), "Fabric", 0.6f, 0.45f, 0.30f, 0f, new Color(1.0f, 0.52f, 0.16f) * 2.4f);
        d["Lampion merah"] = CreateVariant("Art Lampion Merah", Hex("F25B45"), "Fabric", 0.7f, 0.45f, 0.30f, 0f, new Color(1.0f, 0.24f, 0.12f) * 2.4f);
        d["Marka"] = CreateVariant("Art Marka", Hex("FFF0D2"), "Concrete", 0.5f, 0.30f, 0.25f, 0f, black);
        d["Beton"] = CreateVariant("Art Beton", Hex("FFF0DA"), "Concrete", 0.35f, 0.75f, 0.15f, 0f, black);
        d["Atap"] = CreateVariant("Art Atap", Hex("23263E"), "Roof", 0.25f, 0.70f, 0.35f, 0f, black);
        d["Lampu"] = CreateVariant("Art Lampu", Hex("FFF6E0"), "Plaster", 0.8f, 0.10f, 0.70f, 0f, new Color(1.0f, 0.78f, 0.52f) * 3.2f);
        d["Lampu rem"] = CreateVariant("Art Lampu Rem", Hex("FF4A3A"), "Fabric", 0.8f, 0.20f, 0.30f, 0f, new Color(1.0f, 0.16f, 0.10f) * 2.6f);
        d["Sein kiri"] = CreateVariant("Art Sein", Hex("FF9100"), "Plaster", 0.7f, 0.20f, 0.45f, 0f, new Color(1.0f, 0.45f, 0.02f) * 2.6f);
        d["Jendela"] = CreateVariant("Art Jendela", Hex("2B4A66"), "Plaster", 0.5f, 0.08f, 0.86f, 0.10f, new Color(1.0f, 0.60f, 0.30f) * 0.95f);
        return d;
    }

    public static string ApplyWorld()
    {
        Log.Clear();
        AssetDatabase.Refresh();

        var shader = Shader.Find("Bakso/TriplanarLit");
        if (!shader) return "SHADER MISSING";

        // ---------------- 1. base materials ----------------
        int mats = 0, unknown = 0;
        foreach (var guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets/Materials" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!mat) continue;
            if (!mat.shader || (mat.shader.name != "Universal Render Pipeline/Lit" && mat.shader.name != "Bakso/TriplanarLit")) continue; // skip Font Material etc
            Color col = mat.HasProperty("_BaseColor") ? mat.GetColor("_BaseColor") : Color.white;
            if (!Recipes.TryGetValue(mat.name, out var rc)) { unknown++; Log.Add("UNKNOWN MAT " + mat.name + " shader=" + mat.shader.name); continue; }
            Texture2D tex = rc.tex == "None" ? null : Tex(rc.tex);
            if (rc.tex != "None" && !tex) { Log.Add("MISSING TEX " + rc.tex + " for " + mat.name); continue; }
            mat.shader = shader;
            mat.SetColor("_BaseColor", col);
            mat.SetTexture("_BaseMap", tex);
            mat.SetFloat("_Tiling", rc.tiling);
            mat.SetFloat("_DetailStrength", rc.detail);
            mat.SetFloat("_Smoothness", rc.smooth);
            mat.SetFloat("_Metallic", rc.metal);
            mat.SetColor("_EmissionColor", Color.black);
            EditorUtility.SetDirty(mat);
            mats++;
        }
        Log.Add($"base materials updated={mats} unknown={unknown}");

        // ---------------- 2. per-renderer variants ----------------
        var variants = BuildVariants();
        var all = UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        int changed = 0;
        foreach (var r in all)
        {
            string n = r.gameObject.name;
            Material repl = null;
            var cur = r.sharedMaterial;
            switch (n)
            {
                case "Bola lampu": repl = variants["Bola lampu"]; break;
                case "Lampion": repl = cur && cur.name == "Rute DE3437" ? variants["Lampion merah"] : variants["Lampion kuning"]; break;
                case "Marka": repl = variants["Marka"]; break;
                case "Beton":
                case "Balkon": repl = variants["Beton"]; break;
                case "Atap": repl = variants["Atap"]; break;
                case "Lampu": repl = variants["Lampu"]; break;
                case "Lampu rem": repl = variants["Lampu rem"]; break;
                case "Sein kiri": repl = variants["Sein kiri"]; break;
                case "Jendela": repl = variants["Jendela"]; break;
            }
            if (repl == null) continue;
            if (r.sharedMaterials.Length <= 1)
            {
                if (r.sharedMaterial == repl) continue;
                r.sharedMaterial = repl;
                changed++;
            }
            else
            {
                var arr = r.sharedMaterials;
                bool any = false;
                for (int i = 0; i < arr.Length; i++)
                {
                    if (!arr[i]) continue;
                    // only replace the slot whose source family matches
                    if (arr[i].name.StartsWith("Rute ") || arr[i].name == "Bakso 253448" || arr[i].name.StartsWith("Chaos "))
                    {
                        arr[i] = repl; any = true;
                    }
                }
                if (any) { r.sharedMaterials = arr; changed++; }
            }
        }
        Log.Add("renderer overrides=" + changed + "/" + all.Length);

        // ---------------- 3. skybox ----------------
        Directory.CreateDirectory(Art + "Materials");
        string skyPath = Art + "Materials/SkySenja.mat";
        var sky = AssetDatabase.LoadAssetAtPath<Material>(skyPath);
        if (!sky) { sky = new Material(Shader.Find("Skybox/Procedural")) { name = "SkySenja" }; AssetDatabase.CreateAsset(sky, skyPath); }
        sky.SetFloat("_SunDisk", 2f);
        sky.SetFloat("_SunSize", 0.05f);
        sky.SetFloat("_SunSizeConvergence", 5f);
        sky.SetFloat("_AtmosphereThickness", 1.85f);
        sky.SetColor("_SkyTint", new Color(0.58f, 0.46f, 0.70f));
        sky.SetColor("_GroundColor", new Color(0.36f, 0.24f, 0.30f));
        sky.SetFloat("_Exposure", 1.15f);
        EditorUtility.SetDirty(sky);
        RenderSettings.skybox = sky;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.47f, 0.38f, 0.66f);
        RenderSettings.ambientEquatorColor = new Color(0.74f, 0.47f, 0.42f);
        RenderSettings.ambientGroundColor = new Color(0.24f, 0.16f, 0.24f);
        RenderSettings.ambientIntensity = 1.15f;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.88f, 0.55f, 0.42f);
        RenderSettings.fogStartDistance = 8f;
        RenderSettings.reflectionIntensity = 0.8f;

        // ---------------- 4. sun ----------------
        var sun = RenderSettings.sun;
        if (!sun) sun = UnityEngine.Object.FindFirstObjectByType<Light>();
        if (sun)
        {
            sun.useColorTemperature = false;
            sun.color = new Color(1.0f, 0.66f, 0.42f);
            sun.intensity = 2.3f;
            sun.shadowStrength = 0.88f;
            sun.shadowBias = 0.05f;
            sun.shadowNormalBias = 0.4f;
            sun.transform.rotation = Quaternion.Euler(17f, 332f, 0f);
            RenderSettings.sun = sun;
            Log.Add("sun updated: " + sun.name);
        }
        else Log.Add("SUN NOT FOUND");

        // ---------------- 5. cameras ----------------
        foreach (var cam in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.backgroundColor = new Color(0.88f, 0.55f, 0.42f);
            var hd = cam.GetComponent<UniversalAdditionalCameraData>();
            if (!hd) hd = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            hd.renderPostProcessing = true;
            hd.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            hd.antialiasingQuality = AntialiasingQuality.High;
            hd.dithering = true;
            hd.renderShadows = true;
            hd.stopNaN = false;
            EditorUtility.SetDirty(hd);
        }
        Log.Add("cameras updated");

        // ---------------- 6. post volume ----------------
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Settings/SampleSceneProfile.asset");
        if (profile)
        {
            if (profile.TryGet<Tonemapping>(out var tone))
            {
                tone.mode.overrideState = true;
                tone.mode.value = TonemappingMode.ACES;
            }
            if (profile.TryGet<Bloom>(out var bloom))
            {
                bloom.threshold.overrideState = true; bloom.threshold.value = 1.05f;
                bloom.intensity.overrideState = true; bloom.intensity.value = 0.85f;
                bloom.scatter.overrideState = true; bloom.scatter.value = 0.70f;
                bloom.tint.overrideState = true; bloom.tint.value = new Color(1.0f, 0.86f, 0.72f);
                bloom.highQualityFiltering.overrideState = true; bloom.highQualityFiltering.value = true;
            }
            if (profile.TryGet<Vignette>(out var vig))
            {
                vig.intensity.overrideState = true; vig.intensity.value = 0.26f;
                vig.smoothness.overrideState = true; vig.smoothness.value = 0.45f;
                vig.color.overrideState = true; vig.color.value = new Color(0.08f, 0.03f, 0.12f);
            }
            if (profile.TryGet<MotionBlur>(out var mb))
            {
                mb.active = false;
            }
            if (!profile.TryGet<ColorAdjustments>(out var ca)) ca = profile.Add<ColorAdjustments>(true);
            ca.postExposure.overrideState = true; ca.postExposure.value = 0.35f;
            ca.contrast.overrideState = true; ca.contrast.value = 14f;
            ca.saturation.overrideState = true; ca.saturation.value = 10f;
            ca.colorFilter.overrideState = true; ca.colorFilter.value = new Color(1.0f, 0.94f, 0.88f);

            if (!profile.TryGet<WhiteBalance>(out var wb)) wb = profile.Add<WhiteBalance>(true);
            wb.temperature.overrideState = true; wb.temperature.value = 14f;
            wb.tint.overrideState = true; wb.tint.value = 4f;

            if (!profile.TryGet<SplitToning>(out var st)) st = profile.Add<SplitToning>(true);
            st.shadows.overrideState = true; st.shadows.value = new Color(0.40f, 0.34f, 0.58f);
            st.highlights.overrideState = true; st.highlights.value = new Color(1.0f, 0.74f, 0.50f);
            st.balance.overrideState = true; st.balance.value = -8f;

            EditorUtility.SetDirty(profile);
            Log.Add("profile updated: " + string.Join(",", profile.components.Select(c => c ? c.GetType().Name : "null")));
        }
        else Log.Add("PROFILE NOT FOUND");

        AssetDatabase.SaveAssets();

        // persist scene
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        bool saved = EditorSceneManager.SaveScene(scene);
        Log.Add("scene saved=" + saved);
        Log.Add("WORLD_DONE");

        string outPath = @"C:\Users\Nakku\AppData\Local\Temp\opencode\art\world_log.txt";
        File.WriteAllLines(outPath, Log);
        return string.Join("\n", Log);
    }
}

