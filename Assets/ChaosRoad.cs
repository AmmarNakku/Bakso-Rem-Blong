using System;
using UnityEngine;

public sealed class ChaosRoad : MonoBehaviour
{
    [Serializable]
    class Scooter
    {
        public Transform motor;
        public GameObject leftSignal;
        Vector3 start;
        Quaternion rotation;
        float elapsed;
        bool hit;

        public void Capture(JalanBerkelok road)
        {
            start = road.Coordinates(motor);
            rotation = Quaternion.Inverse(road.Facing(start.z)) * motor.rotation;
        }

        public void Reset(JalanBerkelok road)
        {
            elapsed = 0;
            hit = false;
            motor.SetPositionAndRotation(road.World(start), road.Facing(start.z) * rotation);
            leftSignal.SetActive(false);
        }

        public bool Advance(JalanBerkelok road, float dt, float x, float distance)
        {
            if (start.z - distance > 7 || elapsed >= 3) return false;
            elapsed = Mathf.Min(3, elapsed + dt);
            leftSignal.SetActive(elapsed < 2.4f && elapsed % .34f < .19f);
            float turn = Mathf.Clamp01((elapsed - .8f) / 1.8f);
            float lean = Mathf.Sin(turn * Mathf.PI);
            Vector3 pos = start + new Vector3(Mathf.SmoothStep(0, 6, turn), 0, elapsed * 3);
            motor.SetPositionAndRotation(road.World(pos), road.Facing(pos.z) * rotation * Quaternion.Euler(0, 56 * lean, -12 * lean));
            if (hit || Mathf.Abs(pos.z - distance) > 1.45f || Mathf.Abs(pos.x - x) > 1.13f) return false;
            hit = true;
            return true;
        }
    }

    [SerializeField] Scooter[] scooters;
    [SerializeField] Transform[] holes;
    [SerializeField] Transform[] legs;
    [SerializeField] Transform[] meatballs;
    [SerializeField, Range(0, .3f)] float cameraShake = .11f;
    Vector3[] restingPositions;
    Quaternion[] legRotations;
    int nextHole;
    float impact, tilt;

    JalanBerkelok road;
    Vector3[] holePositions;

    public void Initialize(JalanBerkelok path)
    {
        road = path;
        foreach (var scooter in scooters) scooter.Capture(road);
        Array.Sort(holes, (a, b) => RoadPoint(a).z.CompareTo(RoadPoint(b).z));
        holePositions = Array.ConvertAll(holes, RoadPoint);
        restingPositions = Array.ConvertAll(meatballs, ball => ball.localPosition);
        legRotations = Array.ConvertAll(legs, leg => leg.localRotation);
    }

    Vector3 RoadPoint(Transform item) => road.Coordinates(item);

    public void Restart()
    {
        nextHole = 0;
        impact = tilt = 0;
        foreach (var scooter in scooters) scooter.Reset(road);
        Animate(0, 0);
    }

    public bool HitMotor(float dt, float x, float distance)
    {
        bool hit = false;
        foreach (var scooter in scooters) hit |= scooter.Advance(road, dt, x, distance);
        return hit;
    }

    public bool HitHole(float x, float distance)
    {
        if (nextHole >= holes.Length) return false;
        var hole = holes[nextHole];
        var pos = holePositions[nextHole];
        if (distance < pos.z) return false;
        nextHole++;
        return Mathf.Abs(x - pos.x) < .68f + .56f * Mathf.Abs(hole.localScale.x);
    }

    public void Jolt(float roll)
    {
        impact = 1;
        tilt = roll;
    }

    public float Roll => tilt * impact * Mathf.Sin((1 - impact) * 9);
    public Vector3 Shake => cameraShake * impact * impact *
        new Vector3(Mathf.Sin(impact * 61), Mathf.Sin(impact * 87), 0);

    public void Animate(float dt, float travelled)
    {
        impact = Mathf.Max(0, impact - dt / .75f);
        for (int i = 0; i < legs.Length; i++)
        {
            float swing = Mathf.Sin(travelled * 3.6f + i * Mathf.PI) * 32;
            legs[i].localRotation = legRotations[i] * Quaternion.Euler(swing, 0, 0);
        }
        for (int i = 0; i < meatballs.Length; i++)
        {
            float t = Mathf.Clamp01((1 - impact) * (1 + i * .07f));
            float arc = 4 * t * (1 - t);
            Vector3 toss = new Vector3(Mathf.Sin(i * 2.4f) * .8f, 1 + .23f * (i % 3), -.32f);
            meatballs[i].localPosition = restingPositions[i] + toss * arc;
        }
    }
}
