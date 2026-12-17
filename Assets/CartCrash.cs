using System;
using UnityEngine;

public sealed class CartCrash : MonoBehaviour
{
    [Serializable]
    public class Part
    {
        public Transform visual;
        public Rigidbody body;
        Transform parent;
        Vector3 position, velocity, spin;
        Quaternion rotation;

        public void Capture()
        {
            parent = visual.parent;
            position = visual.localPosition;
            rotation = visual.localRotation;
        }

        public void Attach()
        {
            body.transform.SetPositionAndRotation(visual.position, visual.rotation);
            visual.SetParent(body.transform, true);
        }

        public void Restore()
        {
            visual.SetParent(parent, false);
            visual.SetLocalPositionAndRotation(position, rotation);
        }

        public void Pause(bool paused)
        {
            if (paused)
            {
                velocity = body.linearVelocity;
                spin = body.angularVelocity;
            }
            body.isKinematic = paused;
            if (paused) return;
            body.linearVelocity = velocity;
            body.angularVelocity = spin;
        }
    }

    [Header("Tikungan")]
    [Min(.1f)] public float lateralLimit = 5;
    [Min(.05f)] public float tippingTime = .18f;
    [Min(0)] public float launchSpeed = 5;
    [Min(0)] public float scatterSpeed = 4;
    [Min(1)] public float duration = 2.4f;

    [Header("Fisika terguling")]
    public Transform rig;
    public Transform[] leftEdge, rightEdge;
    public GameObject broth;
    public Part cart;
    public Part[] vendor;
    public Part[] meatballs;

    float overload, elapsed;
    bool paused;
    Vector3 cameraStart;
    Quaternion viewStart;
    public bool Active => rig.gameObject.activeSelf;
    public bool Finished => elapsed >= duration;
    public float Lean { get; private set; }

    public void Prepare()
    {
        rig.gameObject.SetActive(false);
        cart.Capture();
        foreach (var part in vendor) part.Capture();
        foreach (var part in meatballs) part.Capture();
    }

    public void ResetCrash()
    {
        overload = elapsed = Lean = 0;
        if (!Active) return;
        SetPaused(false);
        rig.gameObject.SetActive(false);
        cart.Restore();
        foreach (var part in vendor) part.Restore();
        foreach (var part in meatballs) part.Restore();
        broth.SetActive(true);
    }

    public bool Tipping(float lateral, float dt)
    {
        float load = lateral / lateralLimit;
        overload = Mathf.Clamp(overload + dt * (Mathf.Abs(load) >= 1 ? 1 : -3), 0, tippingTime);
        Lean = Mathf.MoveTowards(Lean, Mathf.Clamp(load, -1, 1) * (8 + 15 * overload / tippingTime), 95 * dt);
        return overload >= tippingTime;
    }

    void AlignEdge(Transform[] edge, JalanBerkelok road, float x, float z)
    {
        Vector3 start = road.World(new Vector3(x, 0, z - 5));
        for (int i = 0; i < edge.Length; i++)
        {
            Vector3 end = road.World(new Vector3(x, 0, z - 3 + 2 * i));
            var section = edge[i];
            section.SetPositionAndRotation((start + end) * .5f, Quaternion.LookRotation(end - start, transform.up));
            section.localScale = new Vector3(1, 1, Vector3.Distance(start, end) + .15f);
            start = end;
        }
    }

    public void Launch(Transform camera, JalanBerkelok road, float distance, float side, float speed)
    {
        var heading = road.Facing(distance);
        cameraStart = camera.position;
        viewStart = camera.rotation;
        rig.SetPositionAndRotation(cart.visual.position, heading);
        AlignEdge(leftEdge, road, -4.72f, distance);
        AlignEdge(rightEdge, road, 4.72f, distance);
        // Move each visible piece onto its matching physics body for this crash.
        cart.Attach();
        foreach (var part in vendor) part.Attach();
        foreach (var part in meatballs) part.Attach();
        broth.SetActive(false);
        rig.gameObject.SetActive(true);
        Physics.SyncTransforms();

        Vector3 forward = heading * Vector3.forward;
        Vector3 outward = heading * Vector3.right * side;
        Vector3 up = transform.up;
        cart.body.linearVelocity = forward * (speed * .36f) + up * 2 + outward * 1.3f;
        cart.body.angularVelocity = -forward * 6.5f * side + outward * .8f;

        Vector3 launch = forward * (speed * .24f) + up * launchSpeed - outward * 1.7f;
        Vector3 tumble = outward * 4.4f + forward * side * 2.4f;
        Vector3 pivot = vendor[0].body.worldCenterOfMass;
        foreach (var part in vendor)
        {
            var body = part.body;
            body.linearVelocity = launch + Vector3.Cross(tumble, body.worldCenterOfMass - pivot);
            body.angularVelocity = tumble;
        }
        // Opposite kicks let the arm and leg silhouettes separate in flight.
        for (int i = 2; i < vendor.Length; i++)
            vendor[i].body.angularVelocity += forward * (i % 2 == 0 ? -6 : 6);
        for (int i = 0; i < meatballs.Length; i++)
        {
            float angle = i * 2 * Mathf.PI / meatballs.Length;
            var body = meatballs[i].body;
            Vector3 spread = Mathf.Cos(angle) * outward + Mathf.Sin(angle) * forward;
            body.linearVelocity = forward * 2 + scatterSpeed * (.74f * spread + up * (1.1f + .13f * (i % 3)));
            body.angularVelocity = spread * 7;
        }
    }

    public void SetPaused(bool value)
    {
        if (paused == value) return;
        paused = value;
        cart.Pause(value);
        foreach (var part in vendor) part.Pause(value);
        foreach (var part in meatballs) part.Pause(value);
    }

    public void Follow(Transform camera, float dt)
    {
        if (Finished) return;
        elapsed += dt;
        Vector3 center = (cart.body.worldCenterOfMass + vendor[0].body.worldCenterOfMass) * .5f;
        float t = Mathf.SmoothStep(0, 1, elapsed / .55f);
        Vector3 eye = cameraStart + transform.up * (1.6f * t);
        Quaternion look = Quaternion.LookRotation(center + transform.up * .45f - eye, transform.up);
        camera.SetPositionAndRotation(eye, Quaternion.Slerp(viewStart, look, t));
        if (Finished) SetPaused(true);
    }
}
