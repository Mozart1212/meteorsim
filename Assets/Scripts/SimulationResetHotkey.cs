using UnityEngine;

public class SimulationResetHotkey : MonoBehaviour
{
    [Header("Referanslar")]
    public NBodySimulation simulation;
    public MeteorLauncher launcher;
    public ImpactAnalyzer analyzer;
    public CelestialBody meteor;

    [System.Serializable]
    public class InitState
    {
        public CelestialBody body;
        public Vector3 pos;
        public Vector3 vel;
    }

    [Header("Başlangıç Durumları")]
    public InitState[] init;

    void Start()
    {
        // Başlangıç konumlarını kaydet
        if (simulation != null && simulation.bodies.Count > 0)
        {
            init = new InitState[simulation.bodies.Count];
            for (int i = 0; i < simulation.bodies.Count; i++)
            {
                CelestialBody body = simulation.bodies[i];
                if (body == null) continue;
                init[i] = new InitState
                {
                    body = body,
                    pos = body.transform.position,
                    vel = body.initialVelocity
                };
            }
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F5))
        {
            ResetAll();
        }
    }

    public void ResetAll()
    {
        Debug.Log("🔁 Reset başlatıldı...");

        // 🔸 Patlamaları temizle
        var exps = GameObject.FindGameObjectsWithTag("Explosion");
        foreach (var e in exps)
            Destroy(e);

        // 🔸 Simülasyonu sıfırla
        if (simulation != null)
            simulation.ResetSimulation();

        // 🔸 Gök cisimlerini ilk hallerine döndür
        foreach (var state in init)
        {
            if (state.body == null) continue;

            state.body.transform.position = state.pos;
            state.body.velocity = state.vel;
            state.body.initialVelocity = state.vel;

            if (state.body.TryGetComponent(out Rigidbody rb))
            {
                rb.isKinematic = false;
                rb.linearVelocity = state.vel;
                rb.angularVelocity = Vector3.zero;
            }
        }

        // 🔸 Meteorun reseti (Destroy yok)
        if (meteor != null && meteor.TryGetComponent(out MeteorRayCollision mrc))
        {
            mrc.CancelInvoke();
            mrc.ResetMeteor();
        }

        // 🔸 Launcher çizgilerini ve durumu sıfırla
        if (launcher != null)
            launcher.ResetLauncherState();

        // 🔸 ImpactAnalyzer sonucu temizle
        if (analyzer != null && analyzer.resultText != null)
            analyzer.resultText.text = "";

        Debug.Log("✅ Simülasyon sıfırlandı (meteor silinmeden).");
    }
}
