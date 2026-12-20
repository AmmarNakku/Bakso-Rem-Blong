using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Small runtime-only UI juice: button hover/press squash and panel pop-in.
/// Purely visual (scales transforms); never touches layout, labels or references.</summary>
[DisallowMultipleComponent]
public sealed class UIJuice : MonoBehaviour
{
    static readonly string[] PopTargets = { "Mulai dan hasil", "Bengkel", "Keliling Indonesia", "Rating pelanggan", "Peringatan" };

    void Start()
    {
        foreach (var button in GetComponentsInChildren<Button>(true))
            if (!button.GetComponent<JuicyButton>())
                button.gameObject.AddComponent<JuicyButton>();

        foreach (var name in PopTargets)
        {
            var t = FindDeep(transform, name);
            if (t && !t.GetComponent<JuicyPop>())
                t.gameObject.AddComponent<JuicyPop>();
        }
    }

    static Transform FindDeep(Transform root, string name)
    {
        if (root.name == name) return root;
        for (int i = 0; i < root.childCount; i++)
        {
            var found = FindDeep(root.GetChild(i), name);
            if (found) return found;
        }
        return null;
    }
}

public sealed class JuicyButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    Button button;
    bool hover, down;
    float current = 1f, velocity;

    void Awake() { button = GetComponent<Button>(); }

    bool Ready => button == null || button.interactable;

    public void OnPointerEnter(PointerEventData eventData) { hover = true; }
    public void OnPointerExit(PointerEventData eventData) { hover = false; down = false; }
    public void OnPointerDown(PointerEventData eventData) { if (Ready) down = true; }
    public void OnPointerUp(PointerEventData eventData) { down = false; }

    void OnDisable()
    {
        hover = down = false;
        current = 1f; velocity = 0f;
        transform.localScale = Vector3.one;
    }

    void Update()
    {
        float target = !Ready ? 1f : down ? 0.955f : hover ? 1.045f : 1f;
        current = Mathf.SmoothDamp(current, target, ref velocity, 0.06f, Mathf.Infinity, Time.unscaledDeltaTime);
        if (Mathf.Abs(current - 1f) < 0.0005f && Mathf.Abs(target - 1f) < 0.0005f)
        {
            current = 1f;
            transform.localScale = Vector3.one;
            return;
        }
        transform.localScale = new Vector3(current, current, 1f);
    }
}

public sealed class JuicyPop : MonoBehaviour
{
    const float Duration = 0.22f;
    float t = 1f;

    void OnEnable()
    {
        t = 0f;
        transform.localScale = new Vector3(0.94f, 0.94f, 1f);
    }

    void OnDisable()
    {
        transform.localScale = Vector3.one;
    }

    void Update()
    {
        if (t >= 1f) return;
        t = Mathf.Min(1f, t + Time.unscaledDeltaTime / Duration);
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float u = t - 1f;
        float eased = 1f + c3 * u * u * u + c1 * u * u;
        float s = 0.94f + 0.06f * eased;
        if (t >= 1f) { transform.localScale = Vector3.one; return; }
        transform.localScale = new Vector3(s, s, 1f);
    }
}
