using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class MeteorRayCollision : MonoBehaviour
{
    [Header("Bağlantılar")]
    public ImpactAnalyzer impactAnalyzer;
    public CelestialBody meteorBody;
    public GameObject explosionPrefab;

    [Header("Meteor Özellikleri")]
    public float meteorMass = 1f;
    public float meteorDiameter = 1f;

    [Header("Çarpışma Ayarları")]
    public float checkRadius = 0.5f;
    public float respawnDelay = 3f;

    private bool hasCollided = false;
    private float lastSpeed = 0f;
    private Vector3 prevPos;

    private Rigidbody rb;
    private Renderer rend;
    private TrailRenderer trail;

    private Vector3 startPos;
    private Quaternion startRot;
    private Vector3 startVelocity;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rend = GetComponent<Renderer>();
        trail = GetComponent<TrailRenderer>();
        meteorBody = GetComponent<CelestialBody>();

        startPos = transform.position;
        startRot = transform.rotation;
        startVelocity = meteorBody ? meteorBody.initialVelocity : Vector3.zero;

        prevPos = transform.position;
    }

    void Update()
    {
        if (hasCollided) return;

        // 🔹 Gerçek hız hesaplama (frame bazlı)
        Vector3 delta = transform.position - prevPos;
        float dt = Mathf.Max(Time.deltaTime, 1e-4f);
        lastSpeed = delta.magnitude / dt;
        prevPos = transform.position;

        // 🔹 SphereCast ile çarpışma kontrolü
        if (Physics.SphereCast(transform.position, checkRadius, delta.normalized, out RaycastHit hit, delta.magnitude + 0.5f))
        {
            if (hit.collider.CompareTag("Earth") || hit.collider.CompareTag("Sun"))
            {
                hasCollided = true;
                OnMeteorHit(hit);
            }
        }
    }

    void OnMeteorHit(RaycastHit hit)
    {
        string target = hit.collider.CompareTag("Sun") ? "☀️ Güneş" : "🌍 Dünya";
        Debug.Log($"💥 Meteor {target}'e çarptı! Hız={lastSpeed:F1} m/s");

        // 💣 Patlama efekti
        if (explosionPrefab)
        {
            GameObject exp = Instantiate(explosionPrefab, hit.point, Quaternion.identity);
            exp.tag = "Explosion";
            exp.transform.SetParent(hit.collider.transform, true);
            Destroy(exp, 10f);
        }

        // 🎯 Hızı sıfırla ve görünmez yap
        if (rb)
        {
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        if (meteorBody)
            meteorBody.velocity = Vector3.zero;

        if (rend) rend.enabled = false;
        if (trail)
        {
            trail.emitting = false;
            trail.Clear();
        }

        // 💥 Çarpışma raporu oluştur
        if (impactAnalyzer)
            impactAnalyzer.AnalyzeImpact(meteorMass, meteorDiameter, Mathf.Max(lastSpeed, 0.1f));

        // 🎥 Kamera kuş bakışı moda geçsin
        orbitCamera cam = FindObjectOfType<orbitCamera>();
        if (cam != null)
            cam.ForceKusBakisiMode();

        // 🔄 Meteoru belirli sürede resetle
        Invoke(nameof(ResetMeteor), respawnDelay);
    }

    // 🔁 Artık public — dışarıdan da çağrılabilir (örneğin F5 reset)
    public void ResetMeteor()
    {
        Debug.Log("🌠 Meteor sıfırlandı ve başlangıç pozisyonuna döndü.");

        hasCollided = false;
        transform.position = startPos;
        transform.rotation = startRot;

        if (rb)
        {
            rb.isKinematic = false;
            rb.linearVelocity = startVelocity;
            rb.angularVelocity = Vector3.zero;
        }

        if (meteorBody)
        {
            meteorBody.velocity = startVelocity;
            meteorBody.initialVelocity = startVelocity;
        }

        if (rend)
            rend.enabled = true;

        if (trail)
        {
            trail.Clear();
            trail.emitting = true;
        }

        prevPos = transform.position;
    }
}
