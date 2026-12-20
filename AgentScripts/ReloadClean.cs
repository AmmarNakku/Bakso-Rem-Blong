using System;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class ReloadClean
{
    public static string Run()
    {
        // discard any temporary preview tweaks made in edit mode, then reload the saved scene
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity", OpenSceneMode.Single);
        var sb = new StringBuilder();
        var cv = GameObject.Find("Canvas - Jadi Juragan");
        sb.AppendLine("canvas=" + (cv != null));
        if (cv)
        {
            var comps = cv.GetComponents<Component>().Select(c => c ? c.GetType().Name : "null");
            sb.AppendLine("components=" + string.Join(",", comps));
            var kom = cv.transform.Find("Rating pelanggan/Komentar");
            sb.AppendLine("komentar=" + (kom ? kom.GetComponent<Text>().text : "missing"));
            foreach (var n in new[] { "Toko upgrade", "Pilih map", "Rating pelanggan", "Petunjuk", "Peringatan", "Peringatan save" })
            {
                var t = cv.transform.Find(n);
                sb.AppendLine(n + " active=" + (t ? t.gameObject.activeSelf.ToString() : "missing"));
            }
            int rims = 0, shadows = 0;
            foreach (Transform t in cv.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == "Rim") rims++;
                if (t.name == "MapChip" || t.name == "LevelChip" || t.name == "SpeedChip") { }
            }
            foreach (var img in cv.GetComponentsInChildren<Image>(true))
                if (img.GetComponents<Shadow>().Any(s => s.GetType() == typeof(Shadow))) shadows++;
            sb.AppendLine("rims=" + rims + " shadowedImages=" + shadows);
            var chips = cv.GetComponentsInChildren<Transform>(true).Where(t => t.name.EndsWith("Chip")).Select(t => t.name);
            sb.AppendLine("chips=" + string.Join(",", chips));
            foreach (var t in cv.GetComponentsInChildren<Text>(true).Take(60))
                sb.AppendLine($"text {t.name}: font={t.font.name} size={t.fontSize} col=#{ColorUtility.ToHtmlStringRGBA(t.color)} txt=\"{t.text}\"");
        }
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        sb.AppendLine("dirty=" + scene.isDirty);
        var path = @"C:\Users\Nakku\AppData\Local\Temp\opencode\art\clean_check.txt";
        System.IO.File.WriteAllText(path, sb.ToString());
        return "reloaded; dirty=" + scene.isDirty + "; canvas=" + (cv != null);
    }
}
