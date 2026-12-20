using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public static class UIList
{
    public static string Run()
    {
        var sb = new StringBuilder();
        var canvas = GameObject.Find("Canvas - Jadi Juragan");
        sb.AppendLine("=== DIRECT CHILDREN OF CANVAS (" + canvas.transform.childCount + ") ===");
        for (int i = 0; i < canvas.transform.childCount; i++)
        {
            var c = canvas.transform.GetChild(i);
            var rt = c.GetComponent<RectTransform>();
            var img = c.GetComponent<Image>();
            var txt = c.GetComponent<Text>();
            var btn = c.GetComponent<Button>();
            string desc = "";
            if (img) desc += $" IMG sprite={(img.sprite ? img.sprite.name : "null")} col=#{ColorUtility.ToHtmlStringRGBA(img.color)} type={img.type} rc={img.raycastTarget}";
            if (txt) desc += $" TXT \"{txt.text}\" font={txt.font.name} size={txt.fontSize} col=#{ColorUtility.ToHtmlStringRGBA(txt.color)} bf={txt.resizeTextForBestFit}";
            if (btn) desc += $" BTN trans={btn.transition}";
            sb.AppendLine($"{i:00} {c.name} active={c.gameObject.activeSelf} rt={rt.anchorMin}/{rt.anchorMax} pos={rt.anchoredPosition} size={rt.sizeDelta} ch={c.childCount}{desc}");
        }

        var ui = canvas.GetComponent<JuraganUI>();
        sb.AppendLine("=== JuraganUI REFS ===");
        var so = new SerializedObjectShim(ui);
        foreach (var f in ui.GetType().GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance))
        {
            var v = f.GetValue(ui);
            if (v == null) { sb.AppendLine(f.Name + " = null"); continue; }
            if (v is UnityEngine.Object o) sb.AppendLine(f.Name + " = " + o.name + " (" + o.GetType().Name + ")");
            else if (v is Array arr) sb.AppendLine(f.Name + $" = [{string.Join(", ", arr.Cast<object>().Select(x => x is UnityEngine.Object oo ? oo.name + ":" + oo.GetType().Name : (x?.ToString() ?? "null")))}]");
            else sb.AppendLine(f.Name + " = " + v);
        }
        // components in scene with missing refs?
        foreach (var mb in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (mb == null) { sb.AppendLine("MISSING SCRIPT on some GO"); continue; }
        }
        // any script in scene referencing UI
        sb.AppendLine("=== OTHER UI-RELATED COMPONENTS ===");
        foreach (var t in canvas.GetComponentsInChildren<Transform>(true))
        {
            foreach (var comp in t.GetComponents<Component>())
            {
                if (comp == null) { sb.AppendLine(t.name + ": NULL COMPONENT"); continue; }
                var tn = comp.GetType().Name;
                if (tn != "RectTransform" && tn != "CanvasRenderer" && tn != "Image" && tn != "Text" && tn != "Button" && tn != "Outline" && tn != "Shadow" && tn != "CanvasScaler" && tn != "GraphicRaycaster" && tn != "JuraganUI")
                    sb.AppendLine(t.name + ": " + tn);
            }
        }
        var path = @"C:\Users\Nakku\AppData\Local\Temp\opencode\art\ui_list.txt";
        File.WriteAllText(path, sb.ToString());
        return "written " + sb.Length;
    }

    // tiny shim so we don't need UnityEditor usings
    class SerializedObjectShim
    {
        public SerializedObjectShim(object o) { }
    }
}
