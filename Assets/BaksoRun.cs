using UnityEngine;
using UnityEngine.InputSystem;
using System;

public sealed class BaksoRun : MonoBehaviour
{
    const float DeliverySpeed = 2.5f;
    const float HalfWidth = 1.25f;
    const float HalfLength = 4;

    [Header("Rute")]
    [Min(1)] public float maxSpeed = 9;
    [Min(.1f)] public float acceleration = 3;
    [Min(1)] public float timeLimit = 90;
    [Min(10)] public float visibility = 54;

    [Header("Gang")]
    [SerializeField] Transform cart;
    [SerializeField] Transform followCamera;
    [SerializeField] GameObject[] markers;
    [SerializeField] Transform[] bumps;
    [SerializeField] Transform[] chickens;
    [SerializeField] Transform[] drops;

    [Header("Suara")]
    [SerializeField] AudioSource speaker;
    [SerializeField] AudioClip vendorCall;
    [SerializeField] AudioClip chickenCall;
    [SerializeField] AudioClip cartRattle;
    [SerializeField] AudioClip splash;

    ChaosRoad chaos;
    CartCrash crash;
    float hornCooldown;
    bool[] fleeing;

    Vector3 cartStart, cameraStart;
    Quaternion cartRotation;
    Vector3[] birdStarts;
    float[] crossingTimes;
    int soup, nextBump, nextBird;
    float splashTime, bounce;
    bool braking;
    string spillMessage;

    float x, distance, speed, remaining, messageTime;
    int served;
    bool started;
    string result;
    [SerializeField] JuraganUI ui;
    float orderStart;

    JalanBerkelok road;
    Vector3[] destinations;
    float[] bumpPositions;
    Quaternion cameraRotation;

    Vector3 RoadPosition(Transform item) => road.Coordinates(item);

    public void Prepare()
    {
        road = GetComponent<JalanBerkelok>();
        road.Refresh();
        chaos = GetComponent<ChaosRoad>();
        chaos.Initialize(road);
        crash = GetComponent<CartCrash>();
        crash.Prepare();
        fleeing = new bool[chickens.Length];
        cartStart = transform.InverseTransformPoint(cart.position);
        cartRotation = Quaternion.Inverse(transform.rotation) * cart.rotation;
        cameraStart = transform.InverseTransformPoint(followCamera.position);
        cameraRotation = Quaternion.Inverse(transform.rotation) * followCamera.rotation;
        Array.Sort(markers, (a, b) => RoadPosition(a.transform).z.CompareTo(RoadPosition(b.transform).z));
        Array.Sort(bumps, (a, b) => RoadPosition(a).z.CompareTo(RoadPosition(b).z));
        Array.Sort(chickens, (a, b) => RoadPosition(a).z.CompareTo(RoadPosition(b).z));
        destinations = Array.ConvertAll(markers, marker => RoadPosition(marker.transform));
        bumpPositions = Array.ConvertAll(bumps, bump => RoadPosition(bump).z);
        birdStarts = Array.ConvertAll(chickens, RoadPosition);
        crossingTimes = new float[chickens.Length];
    }

    public void ResetRun()
    {
        speaker.Stop();
        crash.ResetCrash();
        chaos.Restart();
        hornCooldown = 0;
        x = cartStart.x;
        distance = cartStart.z;
        speed = messageTime = served = 0;
        remaining = orderStart = timeLimit;
        ui.NewRound();
        soup = 100;
        nextBump = nextBird = 0;
        splashTime = bounce = 0;
        braking = false;
        for (int i = 0; i < chickens.Length; i++)
        {
            fleeing[i] = false;
            crossingTimes[i] = 0;
            MoveChicken(i);
        }
        UpdateSplash();
        started = false;
        result = null;
        foreach (var marker in markers) marker.SetActive(true);
        PositionCart(0);
    }

    public void StartRound()
    {
        if (ui.Shopping || ui.ChoosingMap) return;
        if (result != null) ResetRun();
        if (started) return;
        started = true;
        ui.menu.SetActive(false);
        speaker.PlayOneShot(vendorCall, .7f);
    }

    void Update()
    {
        var keys = Keyboard.current;
        if (crash.Active && !crash.Finished)
            crash.SetPaused(ui.Shopping || ui.ChoosingMap);
        if (keys == null || ui.ChoosingMap) return;
        if (keys.tKey.wasPressedThisFrame || (ui.Shopping && keys.escapeKey.wasPressedThisFrame))
        {
            ui.ToggleShop();
            return;
        }
        if (ui.Shopping) return;
        if (keys.rKey.wasPressedThisFrame)
        {
            ResetRun();
            return;
        }
        if (keys.enterKey.wasPressedThisFrame) StartRound();
        splashTime = Mathf.Max(0, splashTime - Time.deltaTime);
        UpdateSplash();
        if (crash.Active)
        {
            if (!crash.Finished)
            {
                crash.Follow(followCamera, Time.deltaTime);
                if (crash.Finished) ui.Finish(result);
            }
            return;
        }
        chaos.Animate(Time.deltaTime, distance - cartStart.z);
        if (result != null)
        {
            PositionCart(0);
            return;
        }

        int steer = (keys.dKey.isPressed || keys.rightArrowKey.isPressed ? 1 : 0)
                  - (keys.aKey.isPressed || keys.leftArrowKey.isPressed ? 1 : 0);
        bool brake = keys.spaceKey.isPressed || keys.sKey.isPressed || keys.downArrowKey.isPressed;
        if (!started)
        {
            if (steer == 0 && !brake) return;
            StartRound();
        }
        hornCooldown = Mathf.Max(0, hornCooldown - Time.deltaTime);
        if (keys.hKey.wasPressedThisFrame && hornCooldown <= 0)
        {
            hornCooldown = Mathf.Max(2, vendorCall.length);
            speaker.PlayOneShot(vendorCall, .95f);
            for (int i = nextBird; i < chickens.Length; i++)
                if (birdStarts[i].z - distance <= 12) fleeing[i] = true;
        }
        // Keep contact checks accurate even on slow frames.
        int steps = Mathf.Max(1, Mathf.CeilToInt(Time.deltaTime * 60));
        for (int i = 0; i < steps && result == null; i++)
            Step(steer, brake, Time.deltaTime / steps);
    }

    void Spill(int amount, string reason)
    {
        amount = ui.Loss(amount);
        speaker.PlayOneShot(splash, .55f);
        soup = Mathf.Max(0, soup - amount);
        spillMessage = $"{reason}   -{amount}% kuah";
        splashTime = .95f;
        UpdateSplash();
    }

    void UpdateSplash()
    {
        float t = (.95f - splashTime) / .55f;
        for (int i = 0; i < drops.Length; i++)
        {
            var drop = drops[i];
            if (drop.gameObject.activeSelf != (t < 1)) drop.gameObject.SetActive(t < 1);
            if (t >= 1) continue;
            float angle = i * 2 * Mathf.PI / drops.Length;
            float radius = .25f + t * (1 + i % 3 * .23f);
            drop.localPosition = new Vector3(Mathf.Cos(angle) * radius,
                1.43f + t * (3 + i % 3 * .4f - 5 * t), -.26f + Mathf.Sin(angle) * radius);
        }
    }

    void MoveChicken(int i)
    {
        float t = crossingTimes[i];
        float side = birdStarts[i].x > 0 ? -1 : 1;
        float progress = Mathf.Min(8, t * 3.3f);
        float hop = progress > 0 && progress < 8 ? Mathf.Abs(Mathf.Sin(t * 18)) * .14f : 0;
        chickens[i].position = road.World(birdStarts[i] + new Vector3(progress * side, hop, 0));
    }

    void CheckRoad(float dt)
    {
        bounce = Mathf.Max(0, bounce - dt);
        if (chaos.HitMotor(dt, x, distance))
        {
            chaos.Jolt(-17);
            speed *= .35f;
            speaker.PlayOneShot(cartRattle, .85f);
            Spill(20, "Sein kiri, belok kanan!");
        }
        if (chaos.HitHole(x, distance))
        {
            chaos.Jolt(x < 0 ? 14 : -14);
            speed *= .65f;
            speaker.PlayOneShot(cartRattle, .65f);
            Spill(12, "Jalan berlubang!");
        }
        if (nextBump < bumps.Length && distance >= bumpPositions[nextBump])
        {
            nextBump++;
            speaker.PlayOneShot(cartRattle, speed > ui.SafeSpeed ? .8f : .28f);
            if (speed > ui.SafeSpeed)
            {
                chaos.Jolt(6);
                bounce = .4f;
                Spill(22, "Polisi tidur!");
            }
        }
        for (int i = 0; i < chickens.Length; i++)
        {
            if (birdStarts[i].z - distance > 12 || crossingTimes[i] >= 2.5f) continue;
            if (crossingTimes[i] == 0 && dt > 0) speaker.PlayOneShot(chickenCall, .45f);
            crossingTimes[i] += dt * (fleeing[i] ? 5 : 1);
            MoveChicken(i);
        }
        if (nextBird == chickens.Length) return;
        float gap = birdStarts[nextBird].z - distance;
        if (gap < -1) nextBird++;
        else if (!fleeing[nextBird] && gap <= 1 && Mathf.Abs(RoadPosition(chickens[nextBird]).x - x) < 1)
        {
            nextBird++;
            speaker.PlayOneShot(chickenCall, .8f);
            chaos.Jolt(9);
            Spill(18, "Ayam!");
            speed *= .5f;
        }
    }

    float Curvature(float z)
    {
        return (road.Heading(z + 1) - road.Heading(z - 1)) * .5f * Mathf.Cos(road.Heading(z));
    }

    bool WarnBeforeTurn()
    {
        for (int i = 0; i <= 6; i++)
        {
            float z = distance + speed * i * .2f;
            if (Mathf.Abs(Curvature(z)) * speed * speed > crash.lateralLimit * .9f)
                return true;
        }
        return false;
    }

    void Step(int steer, bool brake, float dt)
    {
        remaining -= dt;
        messageTime -= dt;
        if (brake && !braking && speed > 7 && steer != 0) Spill(8, "Rem mendadak!");
        braking = brake;
        speed = Mathf.MoveTowards(speed, brake ? 0 : maxSpeed, (brake ? ui.BrakePower : acceleration) * dt);
        // Travel at the same speed along the arc, even on a diagonal stretch.
        float heading = road.Heading(distance);
        float lateral = Curvature(distance) * speed * speed;
        float slide = road.drift * lateral;
        distance += speed * Mathf.Cos(heading) * dt;
        x = Mathf.Clamp(x + (steer * ui.Steering - slide) * dt, -2.65f, 2.65f);
        if (crash.Tipping(lateral, dt))
        {
            PositionCart(steer);
            crash.Launch(followCamera, road, distance, -Mathf.Sign(lateral), speed);
            result = "Gerobak terguling!";
            speed = messageTime = soup = 0;
            splashTime = .95f;
            speaker.PlayOneShot(cartRattle);
            speaker.PlayOneShot(splash, .7f);
            return;
        }
        CheckRoad(dt);
        PositionCart(steer);

        Vector3 target = destinations[served];
        float gap = target.z - distance;
        if (soup == 0) result = "Kuah habis!";
        else if (remaining <= 0) result = "Waktu habis!";
        else if (gap < -HalfLength) result = "Pelanggan terlewat!";
        else if (gap <= HalfLength && Mathf.Abs(x - target.x) <= HalfWidth &&
                 brake && speed <= DeliverySpeed)
        {
            markers[served].SetActive(false);
            ui.Deliver(soup, orderStart - remaining);
            orderStart = remaining;
            served++;
            messageTime = 2.6f;
            if (served == markers.Length) result = "Semua bakso terkirim!";
            else speaker.PlayOneShot(vendorCall, .7f);
        }
        if (result != null) ui.Finish(result);
    }

    void PositionCart(int steer)
    {
        float lift = .48f * Mathf.Sin(Mathf.PI * bounce / .4f);
        foreach (float bump in bumpPositions)
            lift = Mathf.Max(lift, .14f * Mathf.Clamp01(1 - Mathf.Abs(distance - bump)));
        cart.SetPositionAndRotation(
            road.World(new Vector3(x, cartStart.y + lift, distance)),
            road.Facing(distance) * cartRotation * Quaternion.Euler(0, steer * 12, -steer * 4 + chaos.Roll + crash.Lean));
        float back = cameraStart.z - cartStart.z;
        float behind = distance + back * Mathf.Cos(road.Heading(distance + back * .5f));
        var center = road.World(new Vector3(0, 0, behind));
        var ahead = road.World(new Vector3(0, 0, distance + 2));
        var view = Quaternion.LookRotation(ahead - center, transform.up);
        float side = cameraStart.x + (x - cartStart.x) * .55f;
        var eye = road.World(new Vector3(side, cameraStart.y, behind));
        followCamera.SetPositionAndRotation(eye + view * chaos.Shake, view * cameraRotation);
    }

    void LateUpdate()
    {
        if (ui.Shopping || ui.ChoosingMap) return;
        ui.orders.text = $"BAKSO   {served} / {markers.Length}";
        ui.broth.text = $"KUAH   {soup}%";
        ui.brothBar.fillAmount = soup / 100f;
        ui.speedTime.text = $"{speed * 3.6f:0} km/j   |   {Mathf.CeilToInt(Mathf.Max(0, remaining))} dtk";
        ui.horn.text = hornCooldown > 0 ? $"H   {hornCooldown:0.0} dtk" : "H   BAKSOOO!";
        ui.feedback.SetActive(messageTime > 0);
        ui.spill.gameObject.SetActive(splashTime > 0 && result == null);
        ui.spill.text = spillMessage;
        bool driving = started && result == null;
        ui.direction.gameObject.SetActive(driving);
        if (driving)
        {
            var target = destinations[served];
            float gap = target.z - distance;
            string side = target.x < 0 ? "KIRI" : "KANAN";
            string hint = $"{side}   /   {Mathf.CeilToInt(gap)} m";
            if (messageTime > 0) hint = "Bakso terkirim!";
            else if (gap <= 9) hint = Mathf.Abs(x - target.x) > HalfWidth ? $"REM + GESER {side}" : "TAHAN REM!";
            else if (nextBump < bumps.Length && bumpPositions[nextBump] - distance <= 11)
                hint = $"POLISI TIDUR  {Mathf.CeilToInt(bumpPositions[nextBump] - distance)} m   |   {ui.SafeSpeed * 3.6f:0} km/j";
            else if (nextBird < chickens.Length && birdStarts[nextBird].z - distance <= 10 &&
                     crossingTimes[nextBird] < 2.3f) hint = fleeing[nextBird] ? "AYAM KABUR!" : "AWAS AYAM!";
            if (WarnBeforeTurn()) hint = "REM!  Risiko terguling";
            ui.direction.text = hint;
        }
    }
}
