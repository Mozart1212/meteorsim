using UnityEngine;

[ExecuteInEditMode]
public class OrbitStarter : MonoBehaviour
{
    [Header("Referanslar")]
    public CelestialBody planet;       // Dünya
    public CelestialBody centralBody;  // Güneş
    public NBodySimulation simulation;

    [Header("Yörünge Ayarları")]
    [Range(0f, 2f)] public float orbitFactor = 1f; // 1 = tam dairesel yörünge
    public bool applyOnStart = true;

    void Start()
    {
        if (applyOnStart)
            ApplyOrbit();
    }

    [ContextMenu("Apply Orbit Now")]
    public void ApplyOrbit()
    {
        if (planet == null || centralBody == null || simulation == null)
        {
            Debug.LogWarning("🚫 OrbitStarter: Eksik referans!");
            return;
        }

        Vector3 dirToPlanet = planet.transform.position - centralBody.transform.position;
        float r = dirToPlanet.magnitude;
        float vOrbit = Mathf.Sqrt(simulation.G * centralBody.Mass / r);

        // hız yönü: merkezden dışa olan vektöre dik
        Vector3 tangent = Vector3.Cross(Vector3.up, dirToPlanet.normalized).normalized;

        // başlangıç hızı uygula
        planet.initialVelocity = tangent * vOrbit * orbitFactor;
        planet.velocity = planet.initialVelocity;

        Debug.Log($"🌍 {planet.name} yörünge hızı: {planet.initialVelocity.magnitude:F4}, yön: {tangent}");
    }
}
