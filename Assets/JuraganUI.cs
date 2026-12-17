using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

public sealed class JuraganUI : MonoBehaviour
{
    [Serializable]
    class Progress
    {
        public int version;
        public long balance;
        public int[] levels;
    }

    [Serializable]
    public class Upgrade
    {
        public Button buy;
        public Text price;
        public Text level;
        [Min(1)] public int baseCost;
    }

    const int MaxLevel = 3;
    const string SaveKey = "BaksoRemBlong.Juragan.v1";
    static readonly CultureInfo Indonesian = CultureInfo.GetCultureInfo("id-ID");

    [Header("Perjalanan")]
    public Text orders, broth, speedTime, direction, spill, horn;
    public Image brothBar;
    public GameObject menu;
    public Text title, summary;
    public Button play;

    [Header("Pendapatan")]
    public Text balance, review, receipt;
    public GameObject feedback;
    public Text saveWarning;
    [Min(1)] public int servingPrice = 10000;
    [Min(0)] public int tipPerStar = 1000;
    [Min(1)] public float fastSeconds = 12;

    [Header("Toko")]
    public Button open, close;
    public GameObject shop;
    public Text shopBalance;
    public Upgrade brakes, suspension, lid, wheels;

    Upgrade[] upgrades;
    Progress progress;
    long earnings, tips;
    int stars, deliveries;
    bool canSave;

    [Header("Keliling Indonesia")]
    public BaksoRun[] routes;
    public Button[] routeButtons;
    public Button openMaps, closeMaps;
    public GameObject mapPanel;
    public Text currentRoute;
    [Tooltip("Urutan map awal, mulai dari 0")]
    public int defaultRoute;
    BaksoRun activeRoute;
    public bool ChoosingMap => mapPanel.activeSelf;

    public bool Shopping => shop.activeSelf;
    public float BrakePower => 13 + progress.levels[0] * 3;
    public float SafeSpeed => 5 + progress.levels[1];
    public float Steering => 4.8f + progress.levels[3] * .7f;
    public int Loss(int amount) => Mathf.RoundToInt(amount * (1 - progress.levels[2] * .15f));

    static string Money(long value) => "Rp" + value.ToString("N0", Indonesian);

    void Start()
    {
        foreach (var route in routes)
        {
            route.Prepare();
            route.gameObject.SetActive(false);
        }
        for (int i = 0; i < routes.Length; i++)
        {
            int index = i;
            routeButtons[i].onClick.AddListener(() => SelectRoute(index));
        }
        openMaps.onClick.AddListener(() => mapPanel.SetActive(true));
        closeMaps.onClick.AddListener(() => mapPanel.SetActive(false));
        upgrades = new[] { brakes, suspension, lid, wheels };
        progress = Read(SaveKey) ?? Read(SaveKey + ".backup");
        canSave = progress != null || !PlayerPrefs.HasKey(SaveKey);
        progress ??= new Progress { version = 1, levels = new int[upgrades.Length] };
        saveWarning.gameObject.SetActive(!canSave);
        play.onClick.AddListener(() => activeRoute.StartRound());
        open.onClick.AddListener(ToggleShop);
        close.onClick.AddListener(ToggleShop);
        for (int i = 0; i < upgrades.Length; i++)
        {
            int index = i;
            upgrades[i].buy.onClick.AddListener(() => Buy(index));
        }
        shop.SetActive(false);
        RefreshShop();
        SelectRoute(Mathf.Clamp(defaultRoute, 0, routes.Length - 1));
    }

    void SelectRoute(int index)
    {
        mapPanel.SetActive(false);
        if (activeRoute == routes[index]) return;
        if (activeRoute != null) activeRoute.gameObject.SetActive(false);
        activeRoute = routes[index];
        activeRoute.gameObject.SetActive(true);
        activeRoute.ResetRun();
        RenderSettings.fogEndDistance = activeRoute.visibility;
        currentRoute.text = activeRoute.name;
    }

    void Update()
    {
        var keys = UnityEngine.InputSystem.Keyboard.current;
        if (keys == null || Shopping) return;
        if (keys.mKey.wasPressedThisFrame || (ChoosingMap && keys.escapeKey.wasPressedThisFrame))
            mapPanel.SetActive(!ChoosingMap);
        else if (ChoosingMap)
        {
            for (int i = 0; i < routes.Length && i < 9; i++)
            {
                var key = UnityEngine.InputSystem.Key.Digit1 + i;
                if (keys[key].wasPressedThisFrame)
                {
                    SelectRoute(i);
                    break;
                }
            }
        }
    }

    Progress Read(string key)
    {
        if (!PlayerPrefs.HasKey(key)) return null;
        try
        {
            var data = JsonUtility.FromJson<Progress>(PlayerPrefs.GetString(key));
            if (data == null || data.version != 1 || data.balance < 0 ||
                data.levels == null || data.levels.Length != upgrades.Length ||
                Array.Exists(data.levels, level => level < 0 || level > MaxLevel)) return null;
            return data;
        }
        catch (ArgumentException) { return null; }
    }

    void Save()
    {
        if (!canSave) return;
        try
        {
            string data = JsonUtility.ToJson(progress);
            PlayerPrefs.SetString(SaveKey, data);
            PlayerPrefs.SetString(SaveKey + ".backup", data);
            PlayerPrefs.Save();
            saveWarning.gameObject.SetActive(false);
        }
        catch (PlayerPrefsException)
        {
            saveWarning.gameObject.SetActive(true);
        }
    }

    public void ToggleShop()
    {
        shop.SetActive(!Shopping);
        if (Shopping) RefreshShop();
    }

    long Cost(int index) => (long)upgrades[index].baseCost * (1 + progress.levels[index]);

    void Buy(int index)
    {
        long cost = Cost(index);
        if (!Shopping || progress.levels[index] >= MaxLevel || progress.balance < cost) return;
        progress.balance -= cost;
        progress.levels[index]++;
        Save();
        RefreshShop();
    }

    void RefreshShop()
    {
        balance.text = shopBalance.text = Money(progress.balance);
        for (int i = 0; i < upgrades.Length; i++)
        {
            var item = upgrades[i];
            bool full = progress.levels[i] >= MaxLevel;
            item.level.text = $"Lv. {progress.levels[i]} / {MaxLevel}";
            item.price.text = full ? "Maksimal" : Money(Cost(i));
            item.buy.interactable = !full && progress.balance >= Cost(i);
        }
    }

    public void NewRound()
    {
        earnings = tips = stars = deliveries = 0;
        feedback.SetActive(false);
        menu.SetActive(true);
        title.text = "BAKSO REM BLONG";
        summary.text = $"Antar bakso  /  {Money(servingPrice)} per mangkuk + tip";
    }

    public void Deliver(int soup, float seconds)
    {
        int rating = Mathf.Clamp(Mathf.CeilToInt(soup / 20f) - Mathf.FloorToInt(seconds / fastSeconds), 1, 5);
        long tip = (rating - 1L) * tipPerStar;
        long income = servingPrice + tip;
        earnings += income;
        tips += tip;
        stars += rating;
        deliveries++;
        progress.balance += income;
        Save();
        RefreshShop();
        string comment = rating switch
        {
            5 => "Mantap, Bang! Masih panas!",
            4 => "Besok mampir lagi, ya!",
            3 => "Lumayan, Bang.",
            2 => "Lain kali lebih hati-hati, Bang.",
            _ => "Waduh, perjuangan banget makan bakso."
        };
        review.text = $"{rating}/5   {comment}";
        receipt.text = $"{Money(servingPrice)}   +   tip {Money(tip)}";
        feedback.SetActive(true);
    }

    public void Finish(string result)
    {
        menu.SetActive(true);
        title.text = result;
        summary.text = deliveries == 0 ? "Belum ada pesanan terkirim" :
            $"{Money(earnings)} termasuk tip {Money(tips)}   /   Rating {(float)stars / deliveries:0.0}/5";
    }
}
