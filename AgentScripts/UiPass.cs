using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class UiPass
{
    const string Art = "Assets/BaksoArt/";
    static Transform Cv;
    static Font fTitan, fSemi, fBold, fX, fMed;
    static readonly List<string> Log = new List<string>();

    static Color C(string hex, float a = 1f)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out var c);
        c.a = a;
        return c;
    }
    static Color A(Color c, float a) { c.a = a; return c; }

    // ---------------- palette ----------------
    static readonly Color Ink = C("1B1E38");
    static readonly Color InkDeep = C("12142A");
    static readonly Color Cream = C("FFF4DA");
    static readonly Color Paper = C("FFF6E4");
    static readonly Color RowBg = C("FBEBCC");
    static readonly Color Amber = C("FFC24B");
    static readonly Color AmberHot = C("FFD36B");
    static readonly Color AmberSoft = C("FFE08A");
    static readonly Color AmberInk = C("8A5A1E");
    static readonly Color Teal = C("1C9183");
    static readonly Color TealDeep = C("146B62");
    static readonly Color Coral = C("E2543C");
    static readonly Color MutEdge = C("D99A3C");
    static readonly Color MapCoral = C("CC5431");
    static readonly Color MapBlue = C("3761A8");
    static readonly Color MapPurple = C("6A3F92");
    static readonly Color ShadowCol = new Color(0.02f, 0.012f, 0.055f, 1f);

    static Sprite Sp(string name)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(Art + "UI/" + name + ".png");
        if (!s) throw new Exception("Sprite missing: " + name);
        return s;
    }

    static Font Ft(string name)
    {
        var f = AssetDatabase.LoadAssetAtPath<Font>(Art + "Fonts/" + name + ".ttf");
        if (!f) throw new Exception("Font missing: " + name);
        return f;
    }

    static Transform T(string path)
    {
        var t = Cv.Find(path);
        if (!t) throw new Exception("UI path not found: " + path);
        return t;
    }

    static RectTransform RT(Transform t) => (RectTransform)t;

    static void Place(Transform t, Vector2 pos, Vector2 size)
    {
        RT(t).anchoredPosition = pos;
        RT(t).sizeDelta = size;
    }

    static Shadow EnsureDropShadow(Graphic g, Vector2 dist, Color col)
    {
        var sh = g.GetComponents<Shadow>().FirstOrDefault(s => s.GetType() == typeof(Shadow));
        if (!sh) sh = g.gameObject.AddComponent<Shadow>();
        sh.effectDistance = dist;
        sh.effectColor = col;
        sh.useGraphicAlpha = true;
        EditorUtility.SetDirty(sh);
        return sh;
    }

    static void EnsureRim(Transform parent, string sprite, Color col)
    {
        var rt = parent.Find("Rim") as RectTransform;
        if (!rt)
        {
            var go = new GameObject("Rim", typeof(RectTransform), typeof(Image));
            rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.SetAsFirstSibling();
        }
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        var img = rt.GetComponent<Image>();
        img.sprite = Sp(sprite);
        img.type = Image.Type.Sliced;
        img.color = col;
        img.raycastTarget = false;
        img.pixelsPerUnitMultiplier = 1f;
        EditorUtility.SetDirty(img);
    }

    // rounded panel with rim + crisp drop shadow
    static void Panel(Transform t, string sprite, Color color, string rimSprite, Color rim, float shadowY, float shadowA)
    {
        var img = t.GetComponent<Image>();
        if (!img) throw new Exception("No Image on " + t.name);
        img.sprite = Sp(sprite);
        img.type = Image.Type.Sliced;
        img.color = color;
        img.pixelsPerUnitMultiplier = 1f;
        img.fillCenter = true;
        img.raycastTarget = true;
        EditorUtility.SetDirty(img);
        EnsureDropShadow(img, new Vector2(0, shadowY), A(ShadowCol, shadowA));
        EnsureRim(t, rimSprite, rim);
    }

    static void ButtonSkin(Transform t, string colorHex, float shadowY = -4f, float shadowA = 0.38f)
    {
        var img = t.GetComponent<Image>();
        if (!img) throw new Exception("No Image on button " + t.name);
        img.sprite = Sp("ui_btn");
        img.type = Image.Type.Sliced;
        img.color = C(colorHex);
        img.pixelsPerUnitMultiplier = 1f;
        img.raycastTarget = true;
        EditorUtility.SetDirty(img);
        EnsureDropShadow(img, new Vector2(0, shadowY), A(ShadowCol, shadowA));
    }

    // small decorative child image placed behind siblings
    static Image Accent(Transform parent, string name, string sprite, Color col, Vector2 pos, Vector2 size, bool sliced = true)
    {
        var rt = parent.Find(name) as RectTransform;
        if (!rt)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.SetAsFirstSibling();
        }
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var img = rt.GetComponent<Image>();
        img.sprite = Sp(sprite);
        img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
        img.color = col;
        img.raycastTarget = false;
        img.pixelsPerUnitMultiplier = 1f;
        EditorUtility.SetDirty(img);
        return img;
    }

    static Text StyleText(string path, Font f, int size, Color col, bool shadow = true, TextAnchor? align = null)
    {
        var t = T(path);
        var txt = t.GetComponent<Text>();
        if (!txt) throw new Exception("No Text: " + path);
        txt.font = f;
        txt.fontSize = size;
        txt.resizeTextForBestFit = true;
        txt.resizeTextMaxSize = size;
        txt.resizeTextMinSize = Mathf.Max(8, Mathf.RoundToInt(size * 0.6f));
        txt.fontStyle = FontStyle.Normal;
        txt.color = col;
        txt.supportRichText = true;
        if (align.HasValue) txt.alignment = align.Value;
        var outline = t.GetComponents<Outline>().FirstOrDefault();
        if (outline)
        {
            outline.effectColor = InkDeep;
            outline.effectDistance = new Vector2(2f, -2f);
            outline.useGraphicAlpha = true;
            EditorUtility.SetDirty(outline);
        }
        else if (shadow)
        {
            EnsureDropShadow(txt, new Vector2(0f, -1.5f), new Color(0.02f, 0.012f, 0.05f, 0.40f));
        }
        EditorUtility.SetDirty(txt);
        return txt;
    }

    public static string Apply()
    {
        Log.Clear();
        var canvasGo = GameObject.Find("Canvas - Jadi Juragan");
        if (!canvasGo) return "CANVAS NOT FOUND";
        Cv = canvasGo.transform;

        fTitan = Ft("TitanOne-Regular");
        fMed = Ft("Poppins-Medium");
        fSemi = Ft("Poppins-SemiBold");
        fBold = Ft("Poppins-Bold");
        fX = Ft("Poppins-ExtraBold");

        // ================= HUD =================
        // --- Status gerobak
        Panel(T("Status gerobak"), "ui_round24", A(Ink, 0.96f), "ui_ring24", A(Amber, 0.22f), -5f, 0.42f);
        StyleText("Status gerobak/Pesanan", fTitan, 19, Cream);
        StyleText("Status gerobak/Kuah", fBold, 14, Amber);
        var meter = T("Status gerobak/Meter").GetComponent<Image>();
        Place(T("Status gerobak/Meter"), new Vector2(0, -24), new Vector2(184, 10));
        meter.sprite = Sp("ui_pill"); meter.type = Image.Type.Sliced; meter.color = C("0D0F22"); meter.raycastTarget = false;
        meter.pixelsPerUnitMultiplier = 1f; EditorUtility.SetDirty(meter);
        var isi = T("Status gerobak/Isi kuah").GetComponent<Image>();
        Place(T("Status gerobak/Isi kuah"), new Vector2(0, -24), new Vector2(184, 10));
        isi.sprite = Sp("ui_fill"); isi.type = Image.Type.Filled; isi.fillMethod = Image.FillMethod.Horizontal; isi.fillOrigin = 0;
        isi.color = Amber; isi.raycastTarget = false; isi.pixelsPerUnitMultiplier = 1f; EditorUtility.SetDirty(isi);

        // --- Buka pilihan map
        Place(T("Buka pilihan map"), new Vector2(132, -145), new Vector2(222, 42));
        ButtonSkin(T("Buka pilihan map"), "1C9183", -4f, 0.36f);
        StyleText("Buka pilihan map/Label", fX, 16, Cream);
        Accent(T("Buka pilihan map"), "MapChip", "ui_pill", A(InkDeep, 0.93f), new Vector2(0, -40), new Vector2(222, 28));
        Place(T("Buka pilihan map/Map aktif"), new Vector2(0, -40), new Vector2(210, 26));
        var mapAktif = StyleText("Buka pilihan map/Map aktif", fSemi, 14, Cream, false);
        foreach (var o in T("Buka pilihan map/Map aktif").GetComponents<Outline>()) UnityEngine.Object.DestroyImmediate(o);

        // --- Dompet
        Panel(T("Dompet"), "ui_round24", A(Ink, 0.96f), "ui_ring24", A(Amber, 0.22f), -5f, 0.42f);
        StyleText("Dompet/Saldo", fTitan, 26, AmberHot);
        StyleText("Dompet/Kecepatan dan waktu", fSemi, 15, Cream);

        // --- Buka toko
        Place(T("Buka toko"), new Vector2(-137, -145), new Vector2(232, 42));
        ButtonSkin(T("Buka toko"), "FFC24B", -4f, 0.36f);
        StyleText("Buka toko/Label", fX, 17, Ink, false);

        // --- Kontrol
        Panel(T("Kontrol"), "ui_round16", A(Ink, 0.94f), "ui_ring16", A(Cream, 0.13f), -4f, 0.34f);
        StyleText("Kontrol/Kemudi", fSemi, 15, Cream);
        StyleText("Kontrol/Klakson", fX, 15, AmberHot);
        StyleText("Kontrol/Ulang", fSemi, 15, Cream);

        // --- Petunjuk & Peringatan (text over world)
        StyleText("Petunjuk", fTitan, 24, AmberHot, false);
        StyleText("Peringatan", fX, 19, Cream, false);
        StyleText("Peringatan save", fBold, 16, C("FF9E86"), false);
        var saveTxt = T("Peringatan save").GetComponent<Text>();
        if (!saveTxt.GetComponent<Outline>()) saveTxt.gameObject.AddComponent<Outline>();
        var saveOut = saveTxt.GetComponent<Outline>();
        saveOut.effectColor = InkDeep; saveOut.effectDistance = new Vector2(1.6f, -1.6f); saveOut.useGraphicAlpha = true;

        // --- Mulai dan hasil
        Panel(T("Mulai dan hasil"), "ui_round24", A(Ink, 0.96f), "ui_ring24", A(Amber, 0.30f), -8f, 0.45f);
        var garis = T("Mulai dan hasil/Garis").GetComponent<Image>();
        Place(T("Mulai dan hasil/Garis"), new Vector2(0, 67), new Vector2(120, 6));
        garis.sprite = Sp("ui_pill"); garis.type = Image.Type.Sliced; garis.color = AmberHot; garis.raycastTarget = false;
        garis.pixelsPerUnitMultiplier = 1f; EditorUtility.SetDirty(garis);
        Place(T("Mulai dan hasil/Judul"), new Vector2(0, 36), new Vector2(482, 46));
        StyleText("Mulai dan hasil/Judul", fTitan, 36, Cream);
        Place(T("Mulai dan hasil/Ringkasan"), new Vector2(0, 1), new Vector2(486, 28));
        StyleText("Mulai dan hasil/Ringkasan", fSemi, 15, A(Cream, 0.94f));
        Place(T("Mulai dan hasil/Mulai"), new Vector2(0, -43), new Vector2(280, 46));
        ButtonSkin(T("Mulai dan hasil/Mulai"), "FFC24B", -4f, 0.42f);
        StyleText("Mulai dan hasil/Mulai/Label", fX, 18, Ink, false);

        // --- Rating pelanggan
        Panel(T("Rating pelanggan"), "ui_round24", Teal, "ui_ring24", A(Cream, 0.25f), -5f, 0.42f);
        Place(T("Rating pelanggan/Komentar"), new Vector2(0, 18), new Vector2(466, 36));
        StyleText("Rating pelanggan/Komentar", fBold, 19, Cream);
        Place(T("Rating pelanggan/Harga dan tip"), new Vector2(0, -17), new Vector2(466, 30));
        StyleText("Rating pelanggan/Harga dan tip", fTitan, 18, AmberHot);

        // ================= TOKO UPGRADE =================
        var shopDim = T("Toko upgrade").GetComponent<Image>();
        shopDim.color = A(C("0B0A18"), 0.80f); shopDim.sprite = null; shopDim.type = Image.Type.Simple; EditorUtility.SetDirty(shopDim);
        Panel(T("Toko upgrade/Bengkel"), "ui_round24", Paper, "ui_ring24", A(MutEdge, 0.55f), -10f, 0.55f);

        var header = T("Toko upgrade/Bengkel/Header");
        Panel(header, "ui_round16", Ink, "ui_ring16", A(Amber, 0.25f), -4f, 0.30f);
        Place(header, new Vector2(0, 198), new Vector2(626, 68));
        Place(T("Toko upgrade/Bengkel/Header/Judul"), new Vector2(-166, 0), new Vector2(292, 46));
        StyleText("Toko upgrade/Bengkel/Header/Judul", fTitan, 27, Cream);
        Place(T("Toko upgrade/Bengkel/Header/Saldo"), new Vector2(172, 0), new Vector2(268, 46));
        StyleText("Toko upgrade/Bengkel/Header/Saldo", fTitan, 25, AmberHot);
        Place(T("Toko upgrade/Bengkel/Petunjuk"), new Vector2(0, 137), new Vector2(592, 28));
        StyleText("Toko upgrade/Bengkel/Petunjuk", fSemi, 15, TealDeep);

        foreach (var rowName in new[] { "Rem", "Suspensi", "Tutup panci", "Roda" })
        {
            string rowPath = "Toko upgrade/Bengkel/" + rowName;
            var row = T(rowPath);
            Panel(row, "ui_round16", RowBg, "ui_ring16", A(MutEdge, 0.55f), -3f, 0.22f);
            StyleText(rowPath + "/Nama", fTitan, 20, Ink, false, TextAnchor.MiddleLeft);
            StyleText(rowPath + "/Efek", fSemi, 14, TealDeep, false, TextAnchor.MiddleLeft);
            Accent(row, "LevelChip", "ui_pill", A(Amber, 0.48f), new Vector2(44, 0), new Vector2(92, 28));
            StyleText(rowPath + "/Level", fBold, 15, Ink, false, TextAnchor.MiddleCenter);
            ButtonSkin(row.Find("Beli"), "1C9183", -3f, 0.34f);
            StyleText(rowPath + "/Beli/Label", fX, 17, Cream, false);
        }

        var tutup = T("Toko upgrade/Bengkel/Tutup toko");
        Place(tutup, new Vector2(0, -206), new Vector2(216, 44));
        ButtonSkin(tutup, "E2543C", -4f, 0.40f);
        StyleText("Toko upgrade/Bengkel/Tutup toko/Label", fX, 17, Cream, false);

        // ================= PILIH MAP =================
        var mapDim = T("Pilih map").GetComponent<Image>();
        mapDim.color = A(C("0B0A18"), 0.82f); mapDim.sprite = null; mapDim.type = Image.Type.Simple; EditorUtility.SetDirty(mapDim);
        Panel(T("Pilih map/Keliling Indonesia"), "ui_round24", Paper, "ui_ring24", A(MutEdge, 0.55f), -10f, 0.55f);

        var mapHeader = T("Pilih map/Keliling Indonesia/Judul");
        Panel(mapHeader, "ui_round16", Ink, "ui_ring16", A(Amber, 0.25f), -4f, 0.30f);
        Place(mapHeader, new Vector2(0, 201), new Vector2(720, 74));
        StyleText("Pilih map/Keliling Indonesia/Judul/Teks", fTitan, 31, AmberHot);

        var cards = new (string name, string hex)[]
        {
            ("Gang Kampung", "1C9183"),
            ("Pasar Tradisional", "CC5431"),
            ("Perumahan Elite", "3761A8"),
            ("Turunan Pegunungan Ekstrem", "6A3F92"),
        };
        foreach (var (name, hex) in cards)
        {
            string cardPath = "Pilih map/Keliling Indonesia/" + name;
            var card = T(cardPath);
            Panel(card, "ui_round16", C(hex), "ui_ring16", A(Cream, 0.28f), -4f, 0.36f);
            Accent(card, "SpeedChip", "ui_pill", new Color(1f, 1f, 1f, 0.16f), new Vector2(0, 41), new Vector2(172, 24));
            Place(card.Find("Label"), new Vector2(0, 4), new Vector2(328, 32));
            StyleText(cardPath + "/Label", fTitan, 21, Cream);
            Place(card.Find("Tombol dan kecepatan"), new Vector2(0, 41), new Vector2(300, 21));
            StyleText(cardPath + "/Tombol dan kecepatan", fBold, 14, AmberSoft, false);
            Place(card.Find("Keterangan"), new Vector2(0, -32), new Vector2(326, 28));
            StyleText(cardPath + "/Keterangan", fSemi, 14, A(Cream, 0.95f));
        }

        Place(T("Pilih map/Keliling Indonesia/Info"), new Vector2(0, -155), new Vector2(710, 30));
        StyleText("Pilih map/Keliling Indonesia/Info", fSemi, 14, C("4B4660"), false);
        var kembali = T("Pilih map/Keliling Indonesia/Kembali");
        Place(kembali, new Vector2(0, -204), new Vector2(228, 46));
        ButtonSkin(kembali, "1B1E38", -4f, 0.42f);
        StyleText("Pilih map/Keliling Indonesia/Kembali/Label", fX, 17, Cream, false);

        // ================= BUTTON STATES =================
        int btnCount = 0;
        foreach (var b in Cv.GetComponentsInChildren<Button>(true))
        {
            var cb = b.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1f, 0.975f, 0.92f, 1f);
            cb.pressedColor = new Color(0.82f, 0.78f, 0.72f, 1f);
            cb.selectedColor = Color.white;
            cb.disabledColor = new Color(0.60f, 0.58f, 0.56f, 0.64f);
            cb.colorMultiplier = 1f;
            cb.fadeDuration = 0.08f;
            b.colors = cb;
            b.transition = Selectable.Transition.ColorTint;
            if (!b.targetGraphic) b.targetGraphic = b.GetComponent<Image>();
            EditorUtility.SetDirty(b);
            btnCount++;
        }
        Log.Add("buttons styled: " + btnCount);

        // make sure every Text in the canvas is marked dirty so the scene diffs cleanly
        foreach (var txt in Cv.GetComponentsInChildren<Text>(true)) EditorUtility.SetDirty(txt);
        foreach (var g in Cv.GetComponentsInChildren<Graphic>(true)) EditorUtility.SetDirty(g);

        AssetDatabase.SaveAssets();
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        bool saved = EditorSceneManager.SaveScene(scene);
        Log.Add("scene saved: " + saved);

        foreach (var c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            c.enabled = false; c.enabled = true;
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)c.transform);
        }
        UnityEditorInternal.InternalEditorUtility.RepaintAllViews();

        Log.Add("UI_DONE");
        File.WriteAllLines(@"C:\Users\Nakku\AppData\Local\Temp\opencode\art\ui_pass_log.txt", Log);
        return string.Join("\n", Log);
    }
}



