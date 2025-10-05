using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(LineRenderer))]
public class MeteorAimer_LivePath : MonoBehaviour
{
    [Header("References")]
    public Rigidbody meteorRb;
    public Transform earthTransform;
    public GravitySystem gravitySystem;

    [Header("Launch Settings")]
    public Vector3 spawnPosition = new Vector3(3000, 0, 0);
    [Tooltip("Başlangıç hızı büyüklüğü")]
    public float speed = 5f;
    [Tooltip("Yatay fırlatma açısı (derece cinsinden)")]
    [Range(-90f, 90f)] public float firlatmaAcisi = 0f;

    [Header("Simülasyon")]
    public float dtSim = 0.1f;
    public int maxSimSteps = 500;

    [Header("Path Drawing")]
    public Color pathColor = Color.yellow;
    public float lineWidth = 0.1f;
    public bool drawSimPath = true;

    private LineRenderer line;

    void Start()
    {
        if (meteorRb == null) meteorRb = GetComponent<Rigidbody>();
        meteorRb.useGravity = false;

        transform.position = spawnPosition;

        // Dünya yönü + açıya göre fırlatma yönü
        Vector3 dirToEarth = (earthTransform.position - transform.position).normalized;
        Vector3 rotatedDir = Quaternion.AngleAxis(firlatmaAcisi, Vector3.up) * dirToEarth;
        meteorRb.linearVelocity = rotatedDir * speed;

        // LineRenderer kur
        line = GetComponent<LineRenderer>();
        line.material = new Material(Shader.Find("Unlit/Color"));
        line.material.color = pathColor;
        line.startWidth = lineWidth;
        line.endWidth = lineWidth;

        if (drawSimPath)
            UpdatePredictedPath();
    }

    void Update()
    {
        if (drawSimPath)
            UpdatePredictedPath(); // her frame canlı yörünge güncelle
    }

    void UpdatePredictedPath()
    {
        if (gravitySystem == null || earthTransform == null) return;

        Vector3 pos = transform.position;
        Vector3 vel = meteorRb.linearVelocity;

        List<Vector3> points = new List<Vector3>();
        for (int i = 0; i < maxSimSteps; i++)
        {
            points.Add(pos);

            Vector3 acc = ComputeAccelerationAt(pos);
            vel += acc * dtSim;
            pos += vel * dtSim;

            float d = Vector3.Distance(pos, earthTransform.position);
            if (d <= EstimateEarthRadius()) break;
        }

        line.positionCount = points.Count;
        line.SetPositions(points.ToArray());
    }

    Vector3 ComputeAccelerationAt(Vector3 pos)
    {
        Vector3 a = Vector3.zero;
        if (gravitySystem == null) return a;

        float G = gravitySystem.G;
        foreach (var rb in gravitySystem.bodies)
        {
            if (rb == null || rb == meteorRb) continue;

            Vector3 dir = rb.position - pos;
            float dist = dir.magnitude;
            dist = Mathf.Max(dist, 1f);
            float accMag = G * rb.mass / (dist * dist);
            a += dir.normalized * accMag;
        }
        return a;
    }

    float EstimateEarthRadius()
    {
        SphereCollider sc = earthTransform.GetComponent<SphereCollider>();
        if (sc != null) return sc.radius * earthTransform.lossyScale.x;
        return Mathf.Max(1f, earthTransform.localScale.x * 0.5f);
    }
}
