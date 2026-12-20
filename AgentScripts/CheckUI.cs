using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public static class CheckUI
{
    public static string Run()
    {
        var sb = new StringBuilder();
        var texts = UnityEngine.Object.FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        sb.AppendLine("texts=" + texts.Length);
        foreach (var t in texts.Take(12))
        {
            var f = t.font;
            var cr = t.canvasRenderer;
            sb.AppendLine($"{t.name}: active={t.gameObject.activeInHierarchy} enabled={t.enabled} font={(f ? f.name : "null")} dyn={(f ? f.dynamic.ToString() : "-")} fontSize={t.fontSize} col=#{ColorUtility.ToHtmlStringRGBA(t.color)} crAlpha={cr.GetAlpha()} mat={(t.material ? t.material.name + "/" + t.material.shader.name : "null")} tex={(f && f.material ? (f.material.mainTexture ? f.material.mainTexture.name + " " + f.material.mainTexture.width + "x" + f.material.mainTexture.height : "notex") : "-")}");
        }
        var canv = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var c in canv)
        {
            Canvas.ForceUpdateCanvases();
            c.enabled = false; c.enabled = true;
            sb.AppendLine($"canvas {c.name} enabled={c.enabled} renderMode={c.renderMode} scale={c.scaleFactor}");
        }
        var cam = Camera.main;
        sb.AppendLine($"maincam={(cam ? cam.name + " path=" + (cam.transform.parent ? cam.transform.parent.name : "-") + " clear=" + cam.clearFlags + " active=" + cam.gameObject.activeInHierarchy : "null")}");
        foreach (var c in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            sb.AppendLine($"cam {c.name} parent={(c.transform.parent ? c.transform.parent.name : "-")} active={c.gameObject.activeInHierarchy} clear={c.clearFlags} bg=#{ColorUtility.ToHtmlStringRGB(c.backgroundColor)} depth={c.depth} rect={c.rect} enabled={c.enabled} target={c.targetTexture}");
        // skybox shader info
        var sky = RenderSettings.skybox;
        sb.AppendLine($"skybox={(sky ? sky.name + " shader=" + (sky.shader ? sky.shader.name + " supported=" + sky.shader.isSupported : "null") : "null")}");
        var tri = Shader.Find("Bakso/TriplanarLit");
        sb.AppendLine($"triplanar supported={(tri ? tri.isSupported.ToString() : "null")}");
        return sb.ToString();
    }
}

