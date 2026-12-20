using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public static class DumpUI
{
    static string R(RectTransform rt)
    {
        return $"ap=({rt.anchoredPosition.x:0.#},{rt.anchoredPosition.y:0.#}) size=({rt.sizeDelta.x:0.#},{rt.sizeDelta.y:0.#}) amin=({rt.anchorMin.x:0.##},{rt.anchorMin.y:0.##}) amax=({rt.anchorMax.x:0.##},{rt.anchorMax.y:0.##}) piv=({rt.pivot.x:0.##},{rt.pivot.y:0.##})";
    }

    static void Walk(Transform t, StringBuilder sb, int depth)
    {
        var rt = t as RectTransform;
        string ind = new string(' ', depth * 2);
        string line = $"{ind}[{t.name}] active={t.gameObject.activeSelf} {(rt ? R(rt) : "")}";
        var comps = t.GetComponents<Component>();
        foreach (var c in comps)
        {
            if (c == null) continue;
            switch (c)
            {
                case CanvasRenderer _: break;
                case RectTransform _: break;
                case Canvas canvas:
                    line += $" | Canvas renderMode={canvas.renderMode} sortingOrder={canvas.sortingOrder} pixelPerfect={canvas.pixelPerfect}";
                    break;
                case CanvasScaler cs:
                    line += $" | Scaler uiScaleMode={cs.uiScaleMode} ref={cs.referenceResolution} match={cs.matchWidthOrHeight} scaleFactor={cs.scaleFactor}";
                    break;
                case GraphicRaycaster _: break;
                case Image img:
                    {
                        string sp = img.sprite ? img.sprite.name + (img.sprite.border.sqrMagnitude > 0 ? "(9)" : "") : "null";
                        line += $" | Image sprite={sp} color=#{ColorUtility.ToHtmlStringRGBA(img.color)} type={img.type} fill={img.fillMethod}:{img.fillAmount:0.##} preserveAspect={img.preserveAspect} raycast={img.raycastTarget} mat={(img.material ? img.material.name : "default")}";
                        break;
                    }
                case RawImage ri: line += $" | RawImage color=#{ColorUtility.ToHtmlStringRGBA(ri.color)}"; break;
                case Text tx:
                    {
                        string s = tx.text.Replace("\n", "\\n");
                        if (s.Length > 40) s = s.Substring(0, 40) + "...";
                        line += $" | Text \"{s}\" font={(tx.font ? tx.font.name : "null")} size={tx.fontSize} style={tx.fontStyle} color=#{ColorUtility.ToHtmlStringRGBA(tx.color)} align={tx.alignment} hOver={tx.horizontalOverflow} vOver={tx.verticalOverflow} bestFit={tx.resizeTextForBestFit} lineSp={tx.lineSpacing} supportRich={tx.supportRichText} raycast={tx.raycastTarget} mat={(tx.material ? tx.material.name : "default")}";
                        break;
                    }
                case Button b:
                    {
                        var cb = b.colors;
                        line += $" | Button interactable={b.interactable} target={(b.targetGraphic ? b.targetGraphic.name : "null")} transition={b.transition} normal=#{ColorUtility.ToHtmlStringRGBA(cb.normalColor)} high=#{ColorUtility.ToHtmlStringRGBA(cb.highlightedColor)} press=#{ColorUtility.ToHtmlStringRGBA(cb.pressedColor)} sel=#{ColorUtility.ToHtmlStringRGBA(cb.selectedColor)} dis=#{ColorUtility.ToHtmlStringRGBA(cb.disabledColor)} fade={cb.fadeDuration} colorMul={b.colors.colorMultiplier} onClicks={b.onClick.GetPersistentEventCount()}";
                        break;
                    }
                case Selectable sel: line += $" | Selectable transition={sel.transition}"; break;
                case Outline o: line += $" | Outline color=#{ColorUtility.ToHtmlStringRGBA(o.effectColor)} dist=({o.effectDistance.x:0.##},{o.effectDistance.y:0.##})"; break;
                case Shadow sh: line += $" | Shadow type={sh.GetType().Name} color=#{ColorUtility.ToHtmlStringRGBA(sh.effectColor)} dist=({sh.effectDistance.x:0.##},{sh.effectDistance.y:0.##})"; break;
                case LayoutGroup lg:
                    line += $" | {lg.GetType().Name} pad=({((RectOffset)typeof(LayoutGroup).GetProperty("padding").GetValue(lg)).left},{((RectOffset)typeof(LayoutGroup).GetProperty("padding").GetValue(lg)).right},{((RectOffset)typeof(LayoutGroup).GetProperty("padding").GetValue(lg)).top},{((RectOffset)typeof(LayoutGroup).GetProperty("padding").GetValue(lg)).bottom})";
                    if (lg is HorizontalOrVerticalLayoutGroup h) line += $" spacing={h.spacing} childControlW={h.childControlWidth} childControlH={h.childControlHeight} childForceW={h.childForceExpandWidth} childForceH={h.childForceExpandHeight} childScaleW={h.childScaleWidth} childScaleH={h.childScaleHeight}";
                    if (lg is GridLayoutGroup g) line += $" cell=({g.cellSize.x:0.#},{g.cellSize.y:0.#}) spacing=({g.spacing.x:0.#},{g.spacing.y:0.#}) constraint={g.constraint}:{g.constraintCount}";
                    break;
                case ContentSizeFitter f: line += $" | CSF h={f.horizontalFit} v={f.verticalFit}"; break;
                case AspectRatioFitter af: line += $" | ARF mode={af.aspectMode} ratio={af.aspectRatio:0.##}"; break;
                case CanvasGroup cg: line += $" | CanvasGroup a={cg.alpha} inter={cg.interactable} blocks={cg.blocksRaycasts}"; break;
                case Mask m: line += $" | Mask showMask={m.showMaskGraphic}"; break;
                case RectMask2D _: line += " | RectMask2D"; break;
                case ScrollRect sr: line += $" | ScrollRect content={(sr.content ? sr.content.name : "null")} viewport={(sr.viewport ? sr.viewport.name : "null")} h={sr.horizontal} v={sr.vertical}"; break;
                default:
                    if (c is MonoBehaviour mb) line += $" | MB {mb.GetType().Name}";
                    else line += $" | {c.GetType().Name}";
                    break;
            }
        }
        sb.AppendLine(line);
        foreach (Transform ch in t) Walk(ch, sb, depth + 1);
    }

    public static string Run()
    {
        var sb = new StringBuilder();
        sb.AppendLine("=== RENDER SETTINGS ===");
        sb.AppendLine($"skybox={(RenderSettings.skybox ? RenderSettings.skybox.name + " shader=" + RenderSettings.skybox.shader.name : "null")}");
        sb.AppendLine($"sun={(RenderSettings.sun ? RenderSettings.sun.name : "null")}");
        sb.AppendLine($"ambientMode={RenderSettings.ambientMode} sky=#{ColorUtility.ToHtmlStringRGB(RenderSettings.ambientSkyColor)} eq=#{ColorUtility.ToHtmlStringRGB(RenderSettings.ambientEquatorColor)} gr=#{ColorUtility.ToHtmlStringRGB(RenderSettings.ambientGroundColor)} intensity={RenderSettings.ambientIntensity} light=#{ColorUtility.ToHtmlStringRGB(RenderSettings.ambientLight)}");
        sb.AppendLine($"fog={RenderSettings.fog} mode={RenderSettings.fogMode} color=#{ColorUtility.ToHtmlStringRGB(RenderSettings.fogColor)} start={RenderSettings.fogStartDistance} end={RenderSettings.fogEndDistance} density={RenderSettings.fogDensity:0.####}");
        sb.AppendLine($"defaultReflectionMode={RenderSettings.defaultReflectionMode} reflectionIntensity={RenderSettings.reflectionIntensity} res={RenderSettings.reflectionBounces} customRefl={(RenderSettings.customReflectionTexture ? RenderSettings.customReflectionTexture.name : "null")}");
        sb.AppendLine($"subtractiveShadowColor=#{ColorUtility.ToHtmlStringRGB(RenderSettings.subtractiveShadowColor)} halo={RenderSettings.haloStrength} flare={RenderSettings.flareStrength}");

        sb.AppendLine("=== QUALITY / URP ===");
        int q = QualitySettings.GetQualityLevel();
        sb.AppendLine($"quality={q} name={QualitySettings.names[q]}");
        var rp = QualitySettings.renderPipeline;
        sb.AppendLine($"rp={(rp ? rp.name : "null")}");
        var gs = UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline;
        sb.AppendLine($"defaultRP={(gs ? gs.name : "null")} currentCamRP={(Camera.main ? Camera.main.actualRenderingPath.ToString() : "-")} colorSpace={QualitySettings.activeColorSpace}");

        // URP asset details
        foreach (var a in Resources.FindObjectsOfTypeAll<UnityEngine.Rendering.RenderPipelineAsset>())
        {
            sb.AppendLine($"RPA {a.name} type={a.GetType().Name}");
            foreach (var f in a.GetType().GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance))
            {
                if (f.Name.Contains("hdr") || f.Name.Contains("MSAA") || f.Name.Contains("RenderScale") || f.Name.Contains("Shadow") || f.Name.Contains("AdditionalLights") || f.Name.Contains("postProcess") || f.Name.Contains("HDR"))
                {
                    var v = f.GetValue(a);
                    if (v is UnityEngine.Rendering.VolumeProfile vp) sb.AppendLine($"   .{f.Name} = VolumeProfile({vp.name})");
                    else sb.AppendLine($"   .{f.Name} = {v}");
                }
            }
        }

        sb.AppendLine("=== CAMERAS ===");
        foreach (var cam in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var hd = cam.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            sb.AppendLine($"Cam {cam.name} path={cam.transform.parent?.name} active={cam.gameObject.activeInHierarchy} tag={cam.tag} fov={cam.fieldOfView} near={cam.nearClipPlane} far={cam.farClipPlane} clearFlags={cam.clearFlags} bg=#{ColorUtility.ToHtmlStringRGB(cam.backgroundColor)} allowHDR={cam.allowHDR} allowMSAA={cam.allowMSAA} depth={cam.depth}");
            if (hd) sb.AppendLine($"   UACD renderPostProcessing={hd.renderPostProcessing} antialiasing={hd.antialiasing} antialiasingQuality={hd.antialiasingQuality} renderShadows={hd.renderShadows} volumeLayerMask={hd.volumeLayerMask.value} dithering={hd.dithering} requiresDepth={hd.requiresDepthTexture} requiresColor={hd.requiresColorTexture}");
        }

        sb.AppendLine("=== LIGHTS ===");
        foreach (var l in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            sb.AppendLine($"Light {l.name} type={l.type} active={l.gameObject.activeInHierarchy} color=#{ColorUtility.ToHtmlStringRGB(l.color)} intensity={l.intensity} range={l.range} shadows={l.shadows} strength={l.shadowStrength} bias={l.shadowBias} normalBias={l.shadowNormalBias} nearPlane={l.shadowNearPlane} temp={l.useColorTemperature}:{l.colorTemperature} mode={l.lightmapBakeType} renderMode={l.renderMode} cull={l.cullingMask} pos={l.transform.position} rot={l.transform.eulerAngles}");
            var hd = l.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalLightData>();
            if (hd) sb.AppendLine($"   UALD renderingLayerMask={hd.renderingLayers} usePipelineSettings={hd.usePipelineSettings}");
        }

        sb.AppendLine("=== VOLUMES ===");
        foreach (var v in UnityEngine.Object.FindObjectsByType<UnityEngine.Rendering.Volume>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            sb.AppendLine($"Volume {v.name} isGlobal={v.isGlobal} priority={v.priority} weight={v.weight} profile={(v.sharedProfile ? v.sharedProfile.name + " " + UnityEditor.AssetDatabase.GetAssetPath(v.sharedProfile) : "null")} layer={v.gameObject.layer}");
            if (v.sharedProfile)
                foreach (var c in v.sharedProfile.components)
                    if (c) sb.AppendLine($"   comp {c.GetType().Name} active={c.active}");
        }
        foreach (var prof in UnityEditor.AssetDatabase.FindAssets("t:VolumeProfile"))
        {
            var p = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.VolumeProfile>(UnityEditor.AssetDatabase.GUIDToAssetPath(prof));
            sb.AppendLine($"ProfileAsset {p.name} path={UnityEditor.AssetDatabase.GetAssetPath(p)} comps={(p.components.Count == 0 ? "-" : string.Join(",", p.components.Select(x => x ? x.GetType().Name : "null")))}");
        }

        sb.AppendLine("=== ENV ASSETS ===");
        sb.AppendLine("layers: " + string.Join(", ", Enumerable.Range(0, 32).Select(i => $"{i}:{LayerMask.LayerToName(i)}").Where(s => !s.EndsWith(":"))));

        sb.AppendLine("=== CANVASES ===");
        foreach (var cv in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var rt = cv.transform as RectTransform;
            sb.AppendLine($"Canvas {cv.name} root={cv.isRootCanvas} mode={cv.renderMode} worldCam={(cv.worldCamera ? cv.worldCamera.name : "null")} plane={cv.planeDistance} order={cv.sortingOrder} layer={cv.gameObject.layer} active={cv.gameObject.activeInHierarchy}");
            Walk(cv.transform, sb, 1);
        }

        sb.AppendLine("=== NON-CANVAS UI / OTHER ROOT LAYERS ===");
        // EventSystem
        foreach (var es in UnityEngine.Object.FindObjectsByType<UnityEngine.EventSystems.EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            sb.AppendLine($"EventSystem {es.name} active={es.gameObject.activeInHierarchy} module={(es.currentInputModule ? es.currentInputModule.GetType().Name : "null")}");

        // scene root stats
        var roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (var r in roots)
        {
            int cnt = r.GetComponentsInChildren<Transform>(true).Length;
            sb.AppendLine($"ROOT {r.name} active={r.activeSelf} children={cnt}");
        }

        var activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        sb.AppendLine($"scene={activeScene.path} dirty={activeScene.isDirty}");

        string outPath = @"C:\Users\Nakku\AppData\Local\Temp\opencode\art\ui_dump.txt";
        File.WriteAllText(outPath, sb.ToString());
        return "written " + outPath + " len=" + sb.Length;
    }
}

