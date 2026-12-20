using System;
using UnityEngine;
using UnityEngine.UI;

public static class Toggle
{
    static Transform T(string n)
    {
        var canvas = GameObject.Find("Canvas - Jadi Juragan");
        if (!canvas) throw new Exception("canvas not found");
        var t = canvas.transform.Find(n);
        if (!t) throw new Exception("child not found: " + n);
        return t;
    }

    public static string Shop()
    {
        T("Toko upgrade").gameObject.SetActive(true);
        return "shop shown";
    }

    public static string Map()
    {
        T("Pilih map").gameObject.SetActive(true);
        return "map shown";
    }

    public static string Rating()
    {
        T("Rating pelanggan").gameObject.SetActive(true);
        return "rating shown";
    }

    public static string Refresh()
    {
        foreach (var c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            c.enabled = false; c.enabled = true;
            Canvas.ForceUpdateCanvases();
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)c.transform);
        }
        UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        return "refreshed";
    }

    public static string Overlays()
    {
        T("Rating pelanggan").gameObject.SetActive(true);
        T("Petunjuk").gameObject.SetActive(true);
        T("Peringatan").gameObject.SetActive(true);
        T("Peringatan save").gameObject.SetActive(true);
        var kom = T("Rating pelanggan/Komentar").GetComponent<Text>();
        kom.text = "5/5   Mantap, Bang! Masih panas!";
        var tip = T("Rating pelanggan/Harga dan tip").GetComponent<Text>();
        tip.text = "Rp10.000   +   tip Rp4.000";
        var pet = T("Petunjuk").GetComponent<Text>();
        pet.text = "KIRI   /   31 m";
        var per = T("Peringatan").GetComponent<Text>();
        per.text = "Kuah tumpah!  -20%";
        return "overlays shown";
    }

    public static string Hide()
    {
        T("Toko upgrade").gameObject.SetActive(false);
        T("Pilih map").gameObject.SetActive(false);
        T("Rating pelanggan").gameObject.SetActive(false);
        T("Petunjuk").gameObject.SetActive(false);
        T("Peringatan").gameObject.SetActive(false);
        T("Peringatan save").gameObject.SetActive(false);
        return "hidden";
    }
}

