using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class LookDev
{
    // ---- tweak these ----
    const float SunR = 1.00f, SunG = 0.80f, SunB = 0.60f, SunI = 2.00f, SunEl = 15f, SunYaw = 332f;
    // sky (Bakso/SkySenja)
    static Color Zen = new Color(0.12f, 0.10f, 0.40f);
    static Color Mid = new Color(0.58f, 0.21f, 0.50f);
    static Color Hor = new Color(1.08f, 0.60f, 0.33f);
    static Color Gnd = new Color(0.10f, 0.07f, 0.14f);
    static Color SunC = new Color(1.00f, 0.80f, 0.55f);
    static Vector4 SunDir = new Vector4(0.50f, 0.21f, -0.84f, 0f);
    static float SunSize = 0.03f, GlowPow = 10f, GlowInt = 1.15f, MidStart = 0.0f, ZenStart = 0.07f, ZenEnd = 0.42f, SkyExp = 1.0f;
    // ambient
    const float AmbSkyR = 0.46f, AmbSkyG = 0.40f, AmbSkyB = 0.70f;
    const float AmbEqR = 0.80f, AmbEqG = 0.54f, AmbEqB = 0.48f;
    const float AmbGrR = 0.26f, AmbGrG = 0.20f, AmbGrB = 0.28f, AmbInt = 1.20f;
    const float FogR = 0.90f, FogG = 0.60f, FogB = 0.46f, FogStart = 6f;
    const float PostExp = 0.28f, Contrast = 9f, Sat = 4f, Temp = 8f, Tint = 2f;
    const float BloomI = 0.70f, BloomTh = 1.05f;

    public static string Apply()
    {
        var skyShader = Shader.Find("Bakso/SkySenja");
        if (!skyShader) return "SKY SHADER MISSING";
        var sky = AssetDatabase.LoadAssetAtPath<Material>("Assets/BaksoArt/Materials/SkySenja.mat");
        sky.shader = skyShader;
        sky.SetColor("_Zenith", Zen);
        sky.SetColor("_Mid", Mid);
        sky.SetColor("_Horizon", Hor);
        sky.SetColor("_Ground", Gnd);
        sky.SetColor("_SunColor", SunC);
        sky.SetVector("_SunDir", SunDir);
        sky.SetFloat("_SunSize", SunSize);
        sky.SetFloat("_GlowPower", GlowPow);
        sky.SetFloat("_GlowIntensity", GlowInt);
        sky.SetFloat("_MidStart", MidStart);
        sky.SetFloat("_ZenithStart", ZenStart);
        sky.SetFloat("_ZenithEnd", ZenEnd);
        sky.SetFloat("_Exposure", SkyExp);
        EditorUtility.SetDirty(sky);
        RenderSettings.skybox = sky;

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(AmbSkyR, AmbSkyG, AmbSkyB);
        RenderSettings.ambientEquatorColor = new Color(AmbEqR, AmbEqG, AmbEqB);
        RenderSettings.ambientGroundColor = new Color(AmbGrR, AmbGrG, AmbGrB);
        RenderSettings.ambientIntensity = AmbInt;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(FogR, FogG, FogB);
        RenderSettings.fogStartDistance = FogStart;

        var sun = RenderSettings.sun;
        sun.color = new Color(SunR, SunG, SunB);
        sun.intensity = SunI;
        sun.transform.rotation = Quaternion.Euler(SunEl, SunYaw, 0f);
        EditorUtility.SetDirty(sun);

        foreach (var cam in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.backgroundColor = new Color(FogR, FogG, FogB);
            EditorUtility.SetDirty(cam);
        }

        var prof = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Settings/SampleSceneProfile.asset");
        prof.TryGet<ColorAdjustments>(out var ca);
        ca.postExposure.Override(PostExp); ca.contrast.Override(Contrast); ca.saturation.Override(Sat);
        prof.TryGet<WhiteBalance>(out var wb);
        wb.temperature.Override(Temp); wb.tint.Override(Tint);
        prof.TryGet<Bloom>(out var bl);
        bl.intensity.Override(BloomI); bl.threshold.Override(BloomTh);
        EditorUtility.SetDirty(prof);
        AssetDatabase.SaveAssets();

        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // make sure uGUI rebuilds text after the save
        foreach (var c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            c.enabled = false; c.enabled = true;
            Canvas.ForceUpdateCanvases();
        }
        UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        return "look applied";
    }
}


