using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(LineRenderer))]
public class MeteorOrbitShowcase : MonoBehaviour
{
    public Rigidbody meteorRb;
    public Transform earthTransform;
    public GravitySystem gravitySystem;

    [Header("Simulation Settings")]
    public float dtSim = 0.1f;
    public int maxSimSteps = 1000;
    [Range(0.1f, 2f)] public float orbitFactor = 0.9f; // <1 = yakalanma, >1 = ka���

    [Header("Visuals")]
    public Color pathColor = new Color(1f, 0.8f, 0.2f, 1f);
    public float lineWidth = 0.3f;

    private LineRenderer line;

    void Start()
    {
        if (!meteorRb) meteorRb = GetComponent<Rigidbody>();
        meteorRb.useGravity = false;

        // D�nya'ya olan uzakl�k
        float r = Vector3.Distance(transform.position, earthTransform.position);
        float G = gravitySystem.G;
        float M = earthTransform.GetComponent<Rigidbody>().mass;
        float vOrbit = Mathf.Sqrt(G * M / r);

        // D�nya'ya dik + biraz i�e e�ik ? eliptik kavis
        Vector3 dirToEarth = (earthTransform.position - transform.position).normalized;
        Vector3 tangent = Vector3.Cross(Vector3.up, dirToEarth).normalized;
        Vector3 launchDir = (tangent + dirToEarth * 0.25f).normalized;

        meteorRb.linearVelocity = launchDir * vOrbit * orbitFactor;

        // �izgi ayarlar�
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
            if (!rb || rb == meteorRb) continue;
            Vector3 r = rb.position - pos;
            float dist = Mathf.Max(r.magnitude, 1f);
            a += r.normalized * (G * rb.mass / (dist * dist));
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
