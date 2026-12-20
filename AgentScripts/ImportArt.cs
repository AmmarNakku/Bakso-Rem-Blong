using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class ImportArt
{
    const string Root = "Assets/BaksoArt";

    static readonly Dictionary<string, Vector4> Borders = new Dictionary<string, Vector4>
    {
        { "ui_round24.png", new Vector4(28, 28, 28, 28) },
        { "ui_round16.png", new Vector4(20, 20, 20, 20) },
        { "ui_round12.png", new Vector4(16, 16, 16, 16) },
        { "ui_pill.png",    new Vector4(16, 16, 16, 16) },
        { "ui_ring24.png",  new Vector4(28, 28, 28, 28) },
        { "ui_ring16.png",  new Vector4(20, 20, 20, 20) },
        { "ui_bar.png",     new Vector4(8, 8, 8, 8) },
        { "ui_shadow.png",  new Vector4(44, 44, 44, 44) },
        { "ui_btn.png",     new Vector4(15, 15, 15, 15) },
        { "ui_fill.png",    new Vector4(16, 16, 16, 16) },
    };

    public static string Run()
    {
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        var log = new List<string>();

        // --- UI sprites
        foreach (var rel in Directory.GetFiles(Path.Combine(Application.dataPath, "BaksoArt/UI"), "*.png"))
        {
            string asset = "Assets/BaksoArt/UI/" + Path.GetFileName(rel);
            var imp = AssetImporter.GetAtPath(asset) as TextureImporter;
            if (!imp) { log.Add("NO_IMPORTER " + asset); continue; }
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = 100;
            imp.mipmapEnabled = false;
            imp.alphaIsTransparency = true;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.filterMode = FilterMode.Bilinear;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            var s = new TextureImporterSettings();
            imp.ReadTextureSettings(s);
            s.spriteMeshType = SpriteMeshType.FullRect;
            s.spriteAlignment = (int)SpriteAlignment.Center;
            s.spriteBorder = Borders.TryGetValue(Path.GetFileName(asset), out var b) ? b : Vector4.zero;
            imp.SetTextureSettings(s);
            imp.SaveAndReimport();
            log.Add("SPRITE " + Path.GetFileName(asset) + " border=" + s.spriteBorder);
        }

        // --- detail textures (linear, repeating, mipmaps)
        foreach (var rel in Directory.GetFiles(Path.Combine(Application.dataPath, "BaksoArt/Textures"), "*.png"))
        {
            string asset = "Assets/BaksoArt/Textures/" + Path.GetFileName(rel);
            var imp = AssetImporter.GetAtPath(asset) as TextureImporter;
            if (!imp) { log.Add("NO_IMPORTER " + asset); continue; }
            imp.textureType = TextureImporterType.Default;
            imp.sRGBTexture = false;
            imp.alphaSource = TextureImporterAlphaSource.None;
            imp.wrapMode = TextureWrapMode.Repeat;
            imp.mipmapEnabled = true;
            imp.filterMode = FilterMode.Trilinear;
            imp.anisoLevel = 4;
            imp.maxTextureSize = 512;
            imp.textureCompression = TextureImporterCompression.CompressedHQ;
            imp.SaveAndReimport();
            log.Add("TEX " + Path.GetFileName(asset));
        }

        // --- normal maps
        string ndir = Path.Combine(Application.dataPath, "BaksoArt/Textures/Normal");
        if (Directory.Exists(ndir))
            foreach (var rel in Directory.GetFiles(ndir, "*.png"))
            {
                string asset = "Assets/BaksoArt/Textures/Normal/" + Path.GetFileName(rel);
                var imp = AssetImporter.GetAtPath(asset) as TextureImporter;
                if (!imp) { log.Add("NO_IMPORTER " + asset); continue; }
                imp.textureType = TextureImporterType.NormalMap;
                imp.wrapMode = TextureWrapMode.Repeat;
                imp.mipmapEnabled = true;
                imp.maxTextureSize = 512;
                imp.textureCompression = TextureImporterCompression.CompressedHQ;
                imp.SaveAndReimport();
                log.Add("NRM " + Path.GetFileName(asset));
            }

        // --- fonts
        foreach (var rel in Directory.GetFiles(Path.Combine(Application.dataPath, "BaksoArt/Fonts"), "*.ttf"))
        {
            string asset = "Assets/BaksoArt/Fonts/" + Path.GetFileName(rel);
            var imp = AssetImporter.GetAtPath(asset) as TrueTypeFontImporter;
            if (!imp) { log.Add("NO_FONT_IMPORTER " + asset); continue; }
            imp.fontTextureCase = FontTextureCase.Dynamic;
            imp.SaveAndReimport();
            var f = AssetDatabase.LoadAssetAtPath<Font>(asset);
            log.Add("FONT " + Path.GetFileName(asset) + " -> " + (f ? f.name : "NULL"));
        }

        // --- shader check
        var sh = Shader.Find("Bakso/TriplanarLit");
        log.Add("SHADER " + (sh ? "FOUND " + sh.name : "MISSING"));
        var nullMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/BaksoArt/Materials/__null.mat");
        log.Add("DONE");

        string outPath = @"C:\Users\Nakku\AppData\Local\Temp\opencode\art\import_log.txt";
        File.WriteAllLines(outPath, log);
        return string.Join("\n", log);
    }
}
