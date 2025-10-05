using UnityEngine;
using TMPro;

public class ImpactAnalyzer : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text resultText;   // Raporu göstereceğimiz TMP alanı

    [Header("Fiziksel Sabitler")]
    public float joulePerTonTNT = 4.184e9f; // 1 ton TNT = 4.184×10⁹ Joule

    /// <summary>
    /// Meteorun çarpma verilerini analiz eder.
    /// </summary>
    public void AnalyzeImpact(float mass, float diameter, float speed)
    {
        // 1️⃣ Hatalı veri kontrolü
        if (mass <= 0 || speed <= 0)
        {
            if (resultText)
                resultText.text = "⚠️ Veri yetersiz — hız veya kütle 0 olamaz.";
            Debug.LogWarning("⚠️ ImpactAnalyzer: Geçersiz veri (mass veya speed sıfır).");
            return;
        }

        // 2️⃣ Kinetik enerji (Joule)
        double kineticEnergy = 0.5 * mass * speed * speed;

        // 3️⃣ TNT eşdeğeri (ton)
        double tntTons = kineticEnergy / joulePerTonTNT;

        // 4️⃣ Mantıklı ölçek seçimi
        string energyLabel;
        double displayValue;
        if (tntTons >= 1e6)
        {
            displayValue = tntTons / 1e6;
            energyLabel = "megaton";
        }
        else if (tntTons >= 1e3)
        {
            displayValue = tntTons / 1e3;
            energyLabel = "kiloton";
        }
        else
        {
            displayValue = tntTons;
            energyLabel = "ton";
        }

        // 5️⃣ Etkileri yorumla
        string effect = GetEffectDescription(displayValue, energyLabel);

        // 6️⃣ UI güncelle
        string report =
            $"☄️ **Asteroid Çarpma Analizi**\n\n" +
            $"📏 Çap: {diameter:F1} m\n" +
            $"⚖️ Kütle: {mass:E2} kg\n" +
            $"💨 Hız: {speed:F1} m/s\n\n" +
            $"💣 Enerji: {displayValue:F2} {energyLabel} TNT eşdeğeri\n\n" +
            $"{effect}";

        if (resultText)
            resultText.text = report;

        Debug.Log(report);
    }

    private string GetEffectDescription(double energyValue, string unit)
    {
        // 7️⃣ Enerjiye göre etkiyi tahmin et
        double megatons = unit switch
        {
            "kiloton" => energyValue / 1000.0,
            "ton" => energyValue / 1e6,
            _ => energyValue
        };

        if (megatons < 0.001)
            return "💥 Küçük patlama — atmosferde yanar, yere ulaşmaz.";
        else if (megatons < 0.01)
            return "🔥 Yerel hasar — küçük krater, çevresel etkiler.";
        else if (megatons < 0.1)
            return "🌋 Orta büyüklükte patlama — şehir büyüklüğünde krater.";
        else if (megatons < 1)
            return "🏙️ Büyük yıkım — yüzlerce km² alan etkilenir.";
        else if (megatons < 10)
            return "🌍 Bölgesel felaket — tsunami ve dev krater oluşturabilir.";
        else
            return "💀 Küresel felaket — iklim değişimi, kitlesel yok oluş riski.";
    }
}
