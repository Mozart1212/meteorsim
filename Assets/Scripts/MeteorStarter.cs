using UnityEngine;

public class MeteorStarter : MonoBehaviour
{
    public Transform earth;
    public float baslangicHizi = 5f;

    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.useGravity = false;

        // Yön: Dünya’ya doğru
        Vector3 dir = (earth.position - transform.position).normalized;

        // Hızı sadece 1 kere veriyoruz (Start'ta)
        rb.linearVelocity = dir * baslangicHizi;
    }
}
