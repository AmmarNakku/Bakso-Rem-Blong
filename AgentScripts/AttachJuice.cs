using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class AttachJuice
{
    public static string Run()
    {
        var go = GameObject.Find("Canvas - Jadi Juragan");
        if (!go) return "canvas missing";
        Type type = null;
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            type = asm.GetType("UIJuice", false);
            if (type != null) break;
        }
        if (type == null) return "UIJuice type not found";
        var comp = go.GetComponent(type);
        if (!comp) comp = go.AddComponent(type);
        EditorUtility.SetDirty(comp);
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        bool saved = EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        return "juice attached=" + (comp != null) + " saved=" + saved + " asm=" + type.Assembly.GetName().Name;
    }
}
