using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(LineRenderer))]
public class OrbitPredictor : MonoBehaviour
{
    [Header("Referanslar")]
    public NBodySimulation simulation;
    public CelestialBody targetBody; // yörüngesi çizilecek cisim
    public CelestialBody referenceBody; // etrafýnda döndüðü cisim (örneðin Güneþ)

    [Header("Simülasyon Parametreleri")]
    public int steps = 500;
    public float dt = 0.5f;
    public Color orbitColor = Color.green;
    public float lineWidth = 0.05f;

    private LineRenderer line;

    void Start()
    {
        line = GetComponent<LineRenderer>();
        line.positionCount = 0;
        line.startWidth = lineWidth;
        line.endWidth = lineWidth;
        line.material = new Material(Shader.Find("Unlit/Color"));
        line.material.color = orbitColor;
    }

    void Update()
    {
        if (simulation == null || targetBody == null || referenceBody == null)
            return;

        DrawPredictedOrbit();
    }

    void DrawPredictedOrbit()
    {
        // Baþlangýç pozisyonu ve hýzý al
        Vector3 pos = targetBody.Position;
        Vector3 vel = targetBody.velocity;

        List<Vector3> points = new List<Vector3>();

        for (int i = 0; i < steps; i++)
        {
            points.Add(pos);

            // Güneþ (veya referans gövde) çekim kuvveti
            Vector3 dir = referenceBody.Position - pos;
            float distSqr = Mathf.Max(dir.sqrMagnitude, 1f);
            Vector3 acc = dir.normalized * (simulation.G * referenceBody.Mass / distSqr);

            // Euler integrasyon
            vel += acc * dt;
            pos += vel * dt;
        }

        line.positionCount = points.Count;
        line.SetPositions(points.ToArray());
    }
}
