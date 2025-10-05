using System.Collections.Generic;
using UnityEngine;

public class GravitySystem : MonoBehaviour
{
    [Header("Physics Settings")]
    public float G = 0.0002f;       // Evrensel çekim sabiti (görsel için artırıldı)
    public float minDistance = 100f; // Aşırı yakın çekimi engeller
    public float maxVelocity = 100f; // Hız limiti
    public List<Rigidbody> bodies = new List<Rigidbody>();

    void FixedUpdate()
    {
        int n = bodies.Count;
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                Rigidbody a = bodies[i];
                Rigidbody b = bodies[j];
                if (!a || !b) continue;

                Vector3 dir = b.position - a.position;
                float dist = dir.magnitude;
                dist = Mathf.Max(dist, minDistance);

                float forceMag = G * (a.mass * b.mass) / (dist * dist);
                Vector3 force = dir.normalized * forceMag;

                a.AddForce(force);
                b.AddForce(-force);
            }
        }

        // 🔒 Hız limiti (güncel API ile)
        foreach (Rigidbody rb in bodies)
        {
            if (!rb) continue;

            if (rb.linearVelocity.magnitude > maxVelocity)
                rb.linearVelocity = rb.linearVelocity.normalized * maxVelocity;
        }
    }
}
