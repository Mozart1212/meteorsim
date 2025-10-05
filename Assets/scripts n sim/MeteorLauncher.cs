using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

[RequireComponent(typeof(LineRenderer))]
public class MeteorLauncher : MonoBehaviour
{
    [Header("Referanslar")]
    public NBodySimulation simulation;
    public CelestialBody meteor;
    public CelestialBody earth;
    public CelestialBody sun;

    [Header("Fırlatma Ayarları")]
    public Vector3 spawnPosition = new Vector3(300f, 20f, 0f);
    [Range(0f, 360f)] public float launchAngle = 0f;
    public float launchSpeed = 15f;

    [Header("Görselleştirme")]
    public float lineLength = 40f;
    public Color directionColor = Color.cyan;
    public Color pathColor = new Color(1f, 0.6f, 0.1f, 1f);
    public int trajectorySteps = 300;
    public float dtSim = 0.2f;

    private bool launched = false;
    private Vector3 launchDir;
    private LineRenderer line;

    // UI elemanları (otomatik atanacak)
    private Slider angleSlider;
    private Slider speedSlider;
    private TMP_Text angleText;
    private TMP_Text speedText;
    private TMP_InputField speedInput;

    void Awake()
    {
        // otomatik referans bulma
        if (simulation == null) simulation = FindObjectOfType<NBodySimulation>();
        if (meteor == null) meteor = GetComponent<CelestialBody>();
        if (earth == null) earth = GameObject.Find("Earth")?.GetComponent<CelestialBody>();
        if (sun == null) sun = GameObject.Find("Sun")?.GetComponent<CelestialBody>();

        // sahnedeki UI objelerini isimlerine göre bul
        foreach (var s in GameObject.FindObjectsOfType<Slider>(true))
        {
            if (s.name.ToLower().Contains("angle")) angleSlider = s;
            if (s.name.ToLower().Contains("speed")) speedSlider = s;
        }

        foreach (var t in GameObject.FindObjectsOfType<TMP_Text>(true))
        {
            if (t.name.ToLower().Contains("angle")) angleText = t;
            if (t.name.ToLower().Contains("speed")) speedText = t;
        }

        speedInput = GameObject.FindObjectOfType<TMP_InputField>(true);

        if (!angleSlider) Debug.LogWarning("⚠️ AngleSlider bulunamadı");
        if (!speedSlider) Debug.LogWarning("⚠️ SpeedSlider bulunamadı");
        if (!angleText) Debug.LogWarning("⚠️ AngleText bulunamadı");
        if (!speedText) Debug.LogWarning("⚠️ SpeedText bulunamadı");
    }

    void Start()
    {
        // çizgi
        line = GetComponent<LineRenderer>();
        line.positionCount = 0;
        line.startWidth = 0.2f;
        line.endWidth = 0.05f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.material.color = pathColor;

        // 🔹 Açı slider ayarları (0°–360°)
        if (angleSlider)
        {
            angleSlider.minValue = 0f;
            angleSlider.maxValue = 360f;
            angleSlider.wholeNumbers = true; // sadece tam derece
            angleSlider.value = launchAngle;
            angleSlider.onValueChanged.AddListener(v =>
            {
                launchAngle = v;
                if (angleText) angleText.text = $"Açı: {launchAngle:F0}°";
            });
        }

        // 🔹 Hız slider ayarları
        if (speedSlider)
        {
            speedSlider.minValue = 1f;
            speedSlider.maxValue = 200f;
            speedSlider.value = launchSpeed;
            speedSlider.onValueChanged.AddListener(v =>
            {
                launchSpeed = v;
                if (speedText) speedText.text = $"Hız: {launchSpeed:F1} m/s";
                if (speedInput) speedInput.text = launchSpeed.ToString("F1");
            });
        }

        // 🔹 Hız girişi
        if (speedInput)
        {
            speedInput.text = launchSpeed.ToString("F1");
            speedInput.onEndEdit.AddListener(OnSpeedInputChanged);
        }

        if (angleText) angleText.text = $"Açı: {launchAngle:F0}°";
        if (speedText) speedText.text = $"Hız: {launchSpeed:F1} m/s";
    }

    void Update()
    {
        if (!launched)
        {
            UpdateMeteorPreview();
            DrawPredictedPath();
            DrawLaunchDirection();
        }

        if (Input.GetKeyDown(KeyCode.Space) && !launched)
        {
            LaunchMeteor();
            simulation?.StartSimulation();
            line.positionCount = 0;
        }

        if (Input.GetKeyDown(KeyCode.R))
            ResetLauncherState();
    }

    void LaunchMeteor()
    {
        if (meteor == null || earth == null) return;

        launched = true;
        meteor.transform.position = spawnPosition;

        Vector3 dirToEarth = (earth.Position - spawnPosition).normalized;
        launchDir = (Quaternion.AngleAxis(launchAngle, Vector3.up) * dirToEarth).normalized;

        meteor.initialVelocity = launchDir * launchSpeed;
        meteor.velocity = meteor.initialVelocity;

        if (simulation != null && !simulation.bodies.Contains(meteor))
            simulation.bodies.Add(meteor);

        Debug.Log($"🚀 Meteor fırlatıldı! Açı: {launchAngle:F0}°, Hız: {launchSpeed:F1} m/s");
    }

    void UpdateMeteorPreview()
    {
        if (meteor == null || launched) return;
        Vector3 dirToEarth = (earth.Position - spawnPosition).normalized;
        Vector3 previewDir = (Quaternion.AngleAxis(launchAngle, Vector3.up) * dirToEarth).normalized;
        meteor.initialVelocity = previewDir * launchSpeed;
    }

    void DrawPredictedPath()
    {
        if (simulation == null || earth == null || meteor == null || line == null) return;

        Vector3 pos = spawnPosition;
        Vector3 vel = GetLaunchVelocity();
        List<Vector3> pts = new List<Vector3>();

        for (int i = 0; i < trajectorySteps; i++)
        {
            pts.Add(pos);
            Vector3 acc = Vector3.zero;
            foreach (var body in simulation.bodies)
            {
                if (body == null || body == meteor) continue;
                Vector3 dir = body.Position - pos;
                float distSqr = Mathf.Max(dir.sqrMagnitude, 1f);
                acc += dir.normalized * (simulation.G * body.Mass / distSqr);
            }

            vel += acc * dtSim;
            pos += vel * dtSim;
            if (pos.magnitude > 2000f) break;
        }

        line.positionCount = pts.Count;
        line.SetPositions(pts.ToArray());
    }

    void DrawLaunchDirection()
    {
        if (earth == null) return;
        Vector3 dirToEarth = (earth.Position - spawnPosition).normalized;
        Vector3 previewDir = (Quaternion.AngleAxis(launchAngle, Vector3.up) * dirToEarth).normalized;
        Debug.DrawRay(spawnPosition, previewDir * lineLength, directionColor);
    }

    Vector3 GetLaunchVelocity()
    {
        if (earth == null) return Vector3.zero;
        Vector3 dirToEarth = (earth.Position - spawnPosition).normalized;
        Vector3 previewDir = (Quaternion.AngleAxis(launchAngle, Vector3.up) * dirToEarth).normalized;
        return previewDir * launchSpeed;
    }

    void OnSpeedInputChanged(string value)
    {
        if (float.TryParse(value, out float newSpeed))
        {
            launchSpeed = Mathf.Clamp(newSpeed, 1f, 200f);
            if (speedSlider) speedSlider.value = launchSpeed;
            if (speedText) speedText.text = $"Hız: {launchSpeed:F1} m/s";
        }
    }

    public void ResetLauncherState()
    {
        launched = false;
        if (line != null) line.positionCount = 0;

        if (angleSlider) angleSlider.value = launchAngle;
        if (speedSlider) speedSlider.value = launchSpeed;
        if (angleText) angleText.text = $"Açı: {launchAngle:F0}°";
        if (speedText) speedText.text = $"Hız: {launchSpeed:F1} m/s";
        if (speedInput) speedInput.text = launchSpeed.ToString("F1");

        Debug.Log("🧭 MeteorLauncher durumu sıfırlandı.");
    }
}
