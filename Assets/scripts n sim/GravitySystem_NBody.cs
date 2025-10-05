using System.Collections.Generic;
using UnityEngine;

public class GravitySystem_NBody : MonoBehaviour
{
    [System.Serializable]
    public class Body
    {
        public string name;
        public Transform transform;
        public double mass;
        public Vector3d position;
        public Vector3d velocity;
        [HideInInspector] public LineRenderer line;
        private List<Vector3> trail;

        public void InitLine(Color color)
        {
            line = transform.gameObject.AddComponent<LineRenderer>();
            line.material = new Material(Shader.Find("Unlit/Color"));
            line.material.color = color;
            line.startWidth = 0.05f;
            line.endWidth = 0.05f;
            trail = new List<Vector3>();
        }

        public void UpdateLine(double scale)
        {
            if (trail == null) return;
            trail.Add(position.ToVector3((float)scale));
            if (trail.Count > 1000) trail.RemoveAt(0);
            line.positionCount = trail.Count;
            line.SetPositions(trail.ToArray());
        }
    }

    [Header("Physics Settings")]
    public double G = 0.001;
    public double timeStep = 20;
    public double unityScale = 0.01;

    [Header("Bodies")]
    public List<Body> bodies = new List<Body>();

    void Start()
    {
        foreach (var b in bodies)
        {
            if (b.transform == null) continue;
            b.position = Vector3d.FromVector3(b.transform.position, unityScale);
            b.InitLine(Random.ColorHSV());
        }

        // Momentum dengeleme
        Vector3d totalMomentum = new Vector3d(0, 0, 0);
        double totalMass = 0;

        foreach (var b in bodies)
        {
            totalMomentum += b.velocity * b.mass;
            totalMass += b.mass;
        }

        Vector3d comVelocity = totalMomentum / totalMass;

        foreach (var b in bodies)
        {
            b.velocity -= comVelocity;
        }
    }

    void FixedUpdate()
    {
        int n = bodies.Count;
        Vector3d[] acc = new Vector3d[n];

        // 1. Kuvvet hesapla
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                Vector3d dir = bodies[j].position - bodies[i].position;
                double distSqr = dir.x * dir.x + dir.y * dir.y + dir.z * dir.z + 1e-6;
                double invDist = 1.0 / System.Math.Sqrt(distSqr);
                double invDist3 = invDist * invDist * invDist;

                Vector3d force = dir * (G * invDist3);
                acc[i] += force * bodies[j].mass;
                acc[j] -= force * bodies[i].mass;
            }
        }

        // 2. Güncelle
        for (int i = 0; i < n; i++)
        {
            bodies[i].velocity += acc[i] * timeStep;
            bodies[i].position += bodies[i].velocity * timeStep;

            if (bodies[i].transform)
                bodies[i].transform.position = bodies[i].position.ToVector3((float)unityScale);

            bodies[i].UpdateLine(unityScale);
        }

        // 3. Çarpışma kontrolü
        CheckCollisions();
    }

    void CheckCollisions()
    {
        if (bodies.Count < 2) return;

        for (int i = 0; i < bodies.Count; i++)
        {
            for (int j = i + 1; j < bodies.Count; j++)
            {
                double dist = (bodies[i].position - bodies[j].position).Magnitude();
                double r1 = bodies[i].transform.localScale.x * 0.5 / unityScale;
                double r2 = bodies[j].transform.localScale.x * 0.5 / unityScale;

                if (dist < r1 + r2)
                {
                    Debug.Log($"💥 IMPACT: {bodies[i].name} hit {bodies[j].name}!");
                }
            }
        }
    }
}
