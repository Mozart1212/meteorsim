using UnityEngine;

public class MeteorCollision : MonoBehaviour
{
    [Header("Efekt Ayarları")]
    public GameObject explosionPrefab;
    public float destroyDelay = 2f;
    public bool destroyOnImpact = false; // ❗ Artık hemen yok olmayacak

    [Header("Patlama Şiddeti")]
    public float minVelocity = 5f;
    public float maxVelocity = 100f;
    public float minScale = 0.5f;
    public float maxScale = 5f;
    public float minLifetime = 0.5f;
    public float maxLifetime = 3f;

    [Header("Ses (Opsiyonel)")]
    public AudioClip explosionSound;
    private AudioSource audioSource;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (explosionSound)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        float impactSpeed = collision.relativeVelocity.magnitude;
        if (impactSpeed < minVelocity) return;

        // 🎆 Patlama gücü hesapla
        float t = Mathf.InverseLerp(minVelocity, maxVelocity, impactSpeed);
        float scale = Mathf.Lerp(minScale, maxScale, t);
        float life = Mathf.Lerp(minLifetime, maxLifetime, t);

        // 🎇 Patlama oluştur
        if (explosionPrefab)
        {
            GameObject explosion = Instantiate(
                explosionPrefab,
                collision.contacts[0].point,
                Quaternion.identity
            );
            explosion.transform.localScale = Vector3.one * scale;

            ParticleSystem ps = explosion.GetComponent<ParticleSystem>();
            if (ps)
            {
                var main = ps.main;
                main.startLifetime = life;
            }

            Destroy(explosion, destroyDelay + life);
        }

        // 💥 Ses çal
        if (explosionSound && audioSource)
        {
            audioSource.pitch = Mathf.Lerp(1.2f, 0.8f, t);
            audioSource.PlayOneShot(explosionSound, Mathf.Lerp(0.6f, 1f, t));
        }

        // 🪨 Meteorun hareketini durdur
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true; // fiziği dondurur
        }

        // ❌ Eğer yok olmasını istersen bunu aç
        if (destroyOnImpact)
        {
            Destroy(gameObject, destroyDelay);
        }
    }
}
