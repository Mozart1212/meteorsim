using System;

public static class hesaplamalar
{
    const double TNT_J = 4.184e15;
    const double g = 9.81;

    public static double kutle(double cap, double yogunluk)
    {
        double r = cap / 2.0;
        return (4.0 / 3.0) * Math.PI * Math.Pow(r, 3) * yogunluk;
    }

    public static double enerji(double kutle, double hiz)
    {
        return 0.5 * kutle * hiz * hiz;
    }

    public static double megaton(double joule)
    {
        return joule / TNT_J;
    }

    public static double krater(double enerji)
    {
        double val = enerji / (2500 * g);
        return 1.8 * Math.Pow(val, 0.25);
    }

    public static double deprem(double enerji)
    {
        return (2.0 / 3.0) * Math.Log10(Math.Max(enerji, 1.0)) - 3.2;
    }

    public static double tsunami(double enerji, double oran = 0.01, double alan = 1e10)
    {
        double Ewater = enerji * oran;
        double rho = 1025;
        return Math.Sqrt(2 * Ewater / (rho * g * alan));
    }

    public static void hepsi(meteorVeri d, bool okyanus)
    {
        d.kutle = kutle(d.cap, d.yogunluk);
        d.enerji = enerji(d.kutle, d.hiz);
        d.megaton = megaton(d.enerji);
        d.krater = krater(d.enerji);
        d.deprem = deprem(d.enerji);
        d.tsunami = okyanus ? tsunami(d.enerji) : 0;
    }
}
