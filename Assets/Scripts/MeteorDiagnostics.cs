using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MeteorDiagnostics : MonoBehaviour
{
    public Rigidbody rb;
    public Transform earth;

    [Header("Initial Speed Test")]
    public bool forceApplyInitialVelocity = true;
    public Vector3 debugDirection = Vector3.right;
    public float debugSpeed = 10f;

    void Reset()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Awake()
    {
        if (!rb) rb = GetComponent<Rigidbody>();

        // Safe default physics settings
        rb.useGravity = false;
        rb.isKinematic = false;
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.constraints = RigidbodyConstraints.None;

        // Wake the body in all Unity versions
        rb.WakeUp();

        Dump("Awake");
    }

    void Start()
    {
        if (forceApplyInitialVelocity)
        {
            Vector3 v = debugDirection.normalized * debugSpeed;
            rb.linearVelocity = v;
            rb.WakeUp();
        }

        Dump("Start");
        Invoke(nameof(LateDump), 0.25f);
    }

    void LateDump()
    {
        Dump("After 0.25s");
        if (rb.linearVelocity.sqrMagnitude < 1e-4f)
        {
            Debug.LogError("❌ Velocity ~0. Another script may be resetting velocity or Rigidbody is kinematic.");
        }
    }

    void Dump(string where)
    {
        Debug.Log(
            $"[MeteorDiagnostics:{where}] " +
            $"isKinematic={rb.isKinematic}, useGravity={rb.useGravity}, " +
            $"drag={rb.linearDamping}, aDrag={rb.angularDamping}, " +
            $"constraints={rb.constraints}, " +
            $"vel={rb.linearVelocity}, pos={transform.position}"
        );
    }
}
