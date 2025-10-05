using System.Collections.Generic;
using UnityEngine;

public class NBodySimulation : MonoBehaviour
{
    [Header("Simülasyon Ayarları")]
    public float G = 0.0001f;
    public float timeStep = 1f;
    [Range(0.1f, 10f)] public float timeScaleMultiplier = 1f;
    public float minDistance = 5f; // 👈 çok yakın çekim limit

    public List<CelestialBody> bodies = new List<CelestialBody>();
    private bool running = false;

    void Start()
    {
        foreach (var body in bodies)
            if (body != null)
                body.velocity = body.initialVelocity;
    }

    void FixedUpdate()
    {
        if (!running) return;

        float dt = timeStep * timeScaleMultiplier;
        Vector3[] accelerations = new Vector3[bodies.Count];

        // 1️⃣ İvme hesapla
        for (int i = 0; i < bodies.Count; i++)
        {
            if (bodies[i] == null || bodies[i].isStaticBody) continue;
            accelerations[i] = CalculateAcceleration(bodies[i]);
        }

        // 2️⃣ Leapfrog integrasyonu
        for (int i = 0; i < bodies.Count; i++)
        {
            CelestialBody b = bodies[i];
            if (b == null || b.isStaticBody) continue;

            // Yarı adımda hız güncelle
            b.velocity += accelerations[i] * (0.5f * dt);

            // Pozisyonu güncelle
            b.transform.position += b.velocity * dt;

            // Yeni ivme hesapla
            Vector3 newAcc = CalculateAcceleration(b);

            // Yeni hız = ortalama ivmeyle
            b.velocity += newAcc * (0.5f * dt);
        }
    }

    Vector3 CalculateAcceleration(CelestialBody body)
    {
        Vector3 acc = Vector3.zero;
        foreach (var other in bodies)
        {
            if (other == null || other == body) continue;

            Vector3 dir = other.Position - body.Position;
            float dist = dir.magnitude;
            dist = Mathf.Max(dist, minDistance); // 👈 çok yakınlarda limit
            float distSqr = dist * dist;
            acc += dir.normalized * (G * other.Mass / distSqr);
        }
        return acc;
    }

    public void StartSimulation() => running = true;
    public void ResetSimulation()
    {
        running = false;
        foreach (var b in bodies)
        {
            if (b == null) continue;
            b.velocity = b.initialVelocity;
        }
    }
}
