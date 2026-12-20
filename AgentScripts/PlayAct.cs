using System;
using UnityEngine;
using UnityEngine.UI;

public static class PlayAct
{
    static Transform Cv() => GameObject.Find("Canvas - Jadi Juragan").transform;

    public static string OpenShop()
    {
        var canvas = GameObject.Find("Canvas - Jadi Juragan");
        canvas.SendMessage("ToggleShop", SendMessageOptions.DontRequireReceiver);
        return "shop toggled; shopActive=" + Cv().Find("Toko upgrade").gameObject.activeSelf;
    }

    public static string CloseShop()
    {
        var canvas = GameObject.Find("Canvas - Jadi Juragan");
        canvas.SendMessage("ToggleShop", SendMessageOptions.DontRequireReceiver);
        return "shopActive=" + Cv().Find("Toko upgrade").gameObject.activeSelf;
    }

    public static string OpenMap()
    {
        var b = Cv().Find("Buka pilihan map").GetComponent<Button>();
        b.onClick.Invoke();
        return "mapActive=" + Cv().Find("Pilih map").gameObject.activeSelf;
    }

    public static string CloseMap()
    {
        var b = Cv().Find("Pilih map/Keliling Indonesia/Kembali").GetComponent<Button>();
        b.onClick.Invoke();
        return "mapActive=" + Cv().Find("Pilih map").gameObject.activeSelf;
    }

    static string Pick(string card)
    {
        Cv().Find("Buka pilihan map").GetComponent<Button>().onClick.Invoke();
        Cv().Find("Pilih map/Keliling Indonesia/" + card).GetComponent<Button>().onClick.Invoke();
        return "picked " + card + "; mapActive=" + Cv().Find("Pilih map").gameObject.activeSelf + " label=" + Cv().Find("Buka pilihan map/Map aktif").GetComponent<Text>().text;
    }

    public static string Pasar() => Pick("Pasar Tradisional");
    public static string Elite() => Pick("Perumahan Elite");
    public static string Ekstrem() => Pick("Turunan Pegunungan Ekstrem");
    public static string Kampung() => Pick("Gang Kampung");

    public static string StartRound()
    {
        var b = Cv().Find("Mulai dan hasil/Mulai").GetComponent<Button>();
        b.onClick.Invoke();
        return "round started; menuActive=" + Cv().Find("Mulai dan hasil").gameObject.activeSelf;
    }
}
