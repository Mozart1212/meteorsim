using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(LineRenderer))]
public class MeteorCustomStart : MonoBehaviour
{
    [Header("Referanslar")]
    public GravitySystem gravitySystem;
    public Transform earthTransform;

    [Header("Başlangıç Ayarları (Inspector)")]
    public float initialSpeed = 8f;
    public float launchAngle = 15f;
    public float mass = 10f;

    [Header("Yörünge Tahmini")]
    public float dtSim = 0.1f;
    public int maxSimSteps = 800;
    public Color pathColor = new Color(1f, 0.8f, 0.2f, 1f);
    public float lineWidth = 0.25f;

    private Rigidbody meteorRb;
    private LineRenderer line;

    void Start()
    {
        meteorRb = GetComponent<Rigidbody>();
        meteorRb.mass = mass;
        meteorRb.useGravity = false;
        meteorRb.linearDamping = 0f;
        meteorRb.angularDamping = 0f;

        // Fırlatma yönü hesapla
        Vector3 rHat = (earthTransform.position - transform.position).normalized;
        Vector3 refAxis = (Mathf.Abs(Vector3.Dot(rHat, Vector3.up)) > 0.99f) ? Vector3.forward : Vector3.up;
        Vector3 tHat = Vector3.Cross(refAxis, rHat).normalized;

        float alpha = launchAngle * Mathf.Deg2Rad;
        Vector3 launchDir = (tHat * Mathf.Cos(alpha) + rHat * Mathf.Sin(alpha)).normalized;

        // 🚀 Hız uygula
        meteorRb.linearVelocity = launchDir * initialSpeed;
        meteorRb.WakeUp();

        // Çizgi ayarları
        line = GetComponent<LineRenderer>();
        line.material = new Material(Shader.Find("Unlit/Color"));
        line.material.color = pathColor;
        line.startWidth = lineWidth;
        line.endWidth = 0.05f;
    }

    void Update()
    {
        DrawPredictedPath();
    }

    void DrawPredictedPath()
    {
        if (gravitySystem == null || earthTransform == null) return;

        Vector3 pos = transform.position;
        Vector3 vel = meteorRb.linearVelocity;
        List<Vector3> pts = new List<Vector3>();

        for (int i = 0; i < maxSimSteps; i++)
        {
            pts.Add(pos);
            Vector3 acc = AccAt(pos);
            vel += acc * dtSim;
            pos += vel * dtSim;

            float d = Vector3.Distance(pos, earthTransform.position);
            if (d <= EarthRadius()) break;
        }

        line.positionCount = pts.Count;
        line.SetPositions(pts.ToArray());
    }

    Vector3 AccAt(Vector3 pos)
    {
        Vector3 a = Vector3.zero;
        float G = gravitySystem.G;
        foreach (var rb in gravitySystem.bodies)
        {
            if (!rb) continue;
            Vector3 dr = rb.position - pos;
            float dist = Mathf.Max(dr.magnitude, 1f);
            a += dr.normalized * (G * rb.mass / (dist * dist));
        }
        return a;
    }

    float EarthRadius()
    {
        var sc = earthTransform.GetComponent<SphereCollider>();
        if (sc) return sc.radius * earthTransform.lossyScale.x;
        return Mathf.Max(1f, earthTransform.localScale.x * 0.5f);
    }
}
