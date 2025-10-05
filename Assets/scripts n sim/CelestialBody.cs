using UnityEngine;

[System.Serializable]
public class CelestialBody : MonoBehaviour
{
    [Header("Fiziksel Özellikler")]
    public float Mass = 1f;         // kg cinsinden kütle
    public float radius = 1f;       // m cinsinden yarıçap
    public bool isStaticBody = false;

    [Header("Başlangıç Hızı (m/s)")]
    public Vector3 initialVelocity;

    [HideInInspector] public Vector3 velocity;
    public Vector3 Position => transform.position;
    public float mass => Mass;      // diğer scriptlerle uyum

    void Start()
    {
        velocity = initialVelocity;
    }

    public void UpdateVelocity(Vector3 acceleration, float timeStep)
    {
        if (!isStaticBody)
            velocity += acceleration * timeStep;
    }

    public void UpdatePosition(float timeStep)
    {
        if (!isStaticBody)
            transform.position += velocity * timeStep;
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radius);
        Gizmos.DrawRay(transform.position, velocity * 0.2f);
    }
#endif
}
