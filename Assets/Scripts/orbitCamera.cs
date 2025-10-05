using UnityEngine;

public class orbitCamera : MonoBehaviour
{
    [Header("Hedefler")]
    public Transform[] hedefler;        // Güneş, Dünya, Meteor...
    public float[] hedefUzakliklar;     // Her hedef için başlangıç uzaklıkları
    public int aktifIndex = 0;

    [Header("Kuş Bakışı Ayarları")]
    public Transform focusTarget;       // 🔹 Kuş bakışı modundaki merkez obje
    public Transform altFocusTarget;    // 🔹 5 tuşuna basıldığında geçilecek obje
    public float kusBakisHeight = 1000f;

    [Header("Kamera Kontrolleri")]
    public float rotateSpeed = 100f;
    public float zoomSpeed = 50f;
    public float minUzaklik = 10f;
    public float maxUzaklik = 3000f;
    public float smoothTime = 0.2f;

    private Vector3 velocity = Vector3.zero;
    private float aciY = 0f;
    private float aciX = 20f;
    private float aktifUzaklik;

    private bool kusBakisiModu = false; // 🌍 4 tuşu ile aktif
    private bool alternateFocus = false; // 5 tuşu ile değişir

    void Start()
    {
        if (hedefUzakliklar.Length == hedefler.Length)
            aktifUzaklik = hedefUzakliklar[aktifIndex];
        else
            aktifUzaklik = 100f;
    }

    void Update()
    {
        // 1-2-3 tuşlarıyla hedef değiştir
        if (Input.GetKeyDown(KeyCode.Alpha1)) SetTarget(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SetTarget(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SetTarget(2);

        // 🔹 4 tuşu → Kuş bakışı moduna geç
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            kusBakisiModu = !kusBakisiModu;
            Debug.Log(kusBakisiModu ? "🦅 Kuş bakışı aktif" : "🌀 Serbest moda döndü");
        }

        // 🔹 5 tuşu → Kuş bakışında merkez objeyi değiştir
        if (kusBakisiModu && Input.GetKeyDown(KeyCode.Alpha5))
        {
            alternateFocus = !alternateFocus;
            if (alternateFocus && altFocusTarget != null)
                Debug.Log($"🎯 Kamera odağı değişti → {altFocusTarget.name}");
            else if (focusTarget != null)
                Debug.Log($"🎯 Kamera odağı değişti → {focusTarget.name}");
        }

        // 🔹 Zoom (her zaman aktif)
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        aktifUzaklik -= scroll * zoomSpeed;
        aktifUzaklik = Mathf.Clamp(aktifUzaklik, minUzaklik, maxUzaklik);

        // 🔹 Sadece serbest modda rotasyon aktif
        if (!kusBakisiModu && Input.GetMouseButton(1))
        {
            aciY += Input.GetAxis("Mouse X") * rotateSpeed * Time.deltaTime;
            aciX -= Input.GetAxis("Mouse Y") * rotateSpeed * Time.deltaTime;
            aciX = Mathf.Clamp(aciX, -80f, 80f);
        }
    }

    void LateUpdate()
    {
        if (kusBakisiModu)
        {
            // 🔹 aktif odağı seç (4 modunda kamera hangi objeye odaklanacak?)
            Transform hedef = alternateFocus && altFocusTarget != null ? altFocusTarget : focusTarget;

            if (hedef != null)
            {
                Vector3 desiredPos = hedef.position + new Vector3(0, aktifUzaklik, 0);
                transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref velocity, smoothTime);
                transform.rotation = Quaternion.Euler(90f, 0f, 0f); // yukarıdan bakış
            }
        }
        else
        {
            // 🌀 Serbest orbit kamera
            if (hedefler.Length == 0) return;
            Transform hedef = hedefler[aktifIndex];
            if (hedef == null) return;

            Quaternion rot = Quaternion.Euler(aciX, aciY, 0);
            Vector3 dir = new Vector3(0, 0, -aktifUzaklik);
            Vector3 desiredPos = hedef.position + rot * dir;

            transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref velocity, smoothTime);
            transform.LookAt(hedef.position);
        }
    }

    void SetTarget(int index)
    {
        aktifIndex = Mathf.Clamp(index, 0, hedefler.Length - 1);
        if (hedefUzakliklar.Length == hedefler.Length)
            aktifUzaklik = hedefUzakliklar[aktifIndex];
    }

    // Diğer scriptlerden kuş bakışı başlatmak için
    public void ForceKusBakisiMode()
    {
        kusBakisiModu = true;
        Debug.Log("🎬 Kamera kuş bakışı moda geçti (Force)");
    }
}
