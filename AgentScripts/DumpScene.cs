using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class DumpScene
{
    public static string Run()
    {
        var sb = new StringBuilder();
        var byName = new SortedDictionary<string, Dictionary<string, int>>();
        int renderers = 0, nullMat = 0;
        foreach (var r in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            renderers++;
            string name = r.gameObject.name;
            foreach (var m in r.sharedMaterials)
            {
                string mn = m ? m.name : "<none>";
                if (!m) nullMat++;
                if (!byName.TryGetValue(name, out var d)) byName[name] = d = new Dictionary<string, int>();
                d[mn] = d.TryGetValue(mn, out var c) ? c + 1 : 1;
            }
        }
        sb.AppendLine("RENDERERS\t" + renderers + "\tNULLMAT\t" + nullMat);
        sb.AppendLine("=== OBJECT NAME -> MATERIALS ===");
        foreach (var kv in byName.OrderByDescending(k => k.Value.Values.Sum()))
        {
            int total = kv.Value.Values.Sum();
            var mats = string.Join(", ", kv.Value.OrderByDescending(x => x.Value).Take(6).Select(x => x.Key + "x" + x.Value));
            sb.AppendLine($"{total}\t{kv.Key}\t{mats}");
        }

        sb.AppendLine("=== MATERIALS ===");
        var seen = new HashSet<string>();
        foreach (var kv in byName)
            foreach (var m in kv.Value.Keys)
                if (seen.Add(m))
                {
                    var mat = Resources.FindObjectsOfTypeAll<Material>().FirstOrDefault(x => x.name == m);
                    if (!mat) { sb.AppendLine(m + "\tMISSING"); continue; }
                    Color c = mat.HasProperty("_BaseColor") ? mat.GetColor("_BaseColor") : Color.white;
                    string hex = ColorUtility.ToHtmlStringRGB(c);
                    float smooth = mat.HasProperty("_Smoothness") ? mat.GetFloat("_Smoothness") : -1;
                    float metal = mat.HasProperty("_Metallic") ? mat.GetFloat("_Metallic") : -1;
                    string path = UnityEditor.AssetDatabase.GetAssetPath(mat);
                    sb.AppendLine($"{m}\t#{hex}\tsmooth={smooth:0.00}\tmetal={metal:0.00}\t{mat.shader.name}\t{path}");
                }

        sb.AppendLine("=== OBJECT SCALES (sample per name) ===");
        foreach (var kv in byName.OrderByDescending(k => k.Value.Values.Sum()).Take(45))
        {
            var r = UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(x => x.name == kv.Key);
            if (r)
            {
                var s = r.transform.lossyScale;
                sb.AppendLine($"{kv.Key}\tscale=({s.x:0.##},{s.y:0.##},{s.z:0.##})\tparent={(r.transform.parent ? r.transform.parent.name : "-")}\tactive={r.gameObject.activeInHierarchy}");
            }
        }

        string outPath = @"C:\Users\Nakku\AppData\Local\Temp\opencode\art\scene_dump.txt";
        File.WriteAllText(outPath, sb.ToString());
        return "written " + outPath + " names=" + byName.Count + " renderers=" + renderers;
    }
}
