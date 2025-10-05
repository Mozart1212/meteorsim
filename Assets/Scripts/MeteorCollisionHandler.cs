using UnityEngine;

public class MeteorCollisionHandler : MonoBehaviour
{
    public GameObject explosionPrefab;
    public ImpactAnalyzer impactAnalyzer;

    [Header("Meteor Özellikleri")]
    public float meteorMass = 1000f;
    public float meteorDiameter = 10f;

    private bool hasCollided = false;

    void Update()
    {
        if (hasCollided) return;

        // Raycast ile çarpışma kontrolü
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, 1f))
        {
            if (hit.collider.CompareTag("Earth"))
            {
                hasCollided = true;
                OnMeteorHit(hit);
            }
        }
    }

    void OnMeteorHit(RaycastHit hit)
    {
        Debug.Log("💥 Meteor Dünya'ya çarptı!");

        // Patlama efekti oluştur
        if (explosionPrefab)
        {
            GameObject exp = Instantiate(explosionPrefab, hit.point, Quaternion.identity);
            exp.transform.SetParent(hit.collider.transform, true);
            Destroy(exp, 10f);
        }

        // Meteor görünmez yap
        Renderer r = GetComponent<Renderer>();
        if (r) r.enabled = false;

        TrailRenderer tr = GetComponent<TrailRenderer>();
        if (tr) tr.enabled = false;

        // Rigidbody’yi durdur
        Rigidbody rb = GetComponent<Rigidbody>();
        float impactSpeed = 0f;

        if (rb)
        {
            impactSpeed = rb.linearVelocity.magnitude;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // 🎯 Çarpışma analizi çağır
        if (impactAnalyzer != null)
        {
            impactAnalyzer.AnalyzeImpact(meteorMass, meteorDiameter, impactSpeed);
            Debug.Log($"📊 Çarpışma analizi: mass={meteorMass}, diameter={meteorDiameter}, speed={impactSpeed:F2}");
        }
        else
        {
            Debug.LogWarning("⚠️ ImpactAnalyzer referansı atanmadı!");
        }

        // Kamera kuş bakışı moda geçsin
        orbitCamera cam = FindObjectOfType<orbitCamera>();
        if (cam != null)
            cam.ForceKusBakisiMode();

        // Meteoru yok et
        Destroy(gameObject, 1f);
    }
}
