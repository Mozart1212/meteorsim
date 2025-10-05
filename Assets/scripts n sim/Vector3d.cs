using UnityEngine;

[System.Serializable]
public struct Vector3d
{
    public double x, y, z;

    public Vector3d(double X, double Y, double Z)
    {
        x = X;
        y = Y;
        z = Z;
    }

    public static Vector3d operator +(Vector3d a, Vector3d b)
        => new Vector3d(a.x + b.x, a.y + b.y, a.z + b.z);

    public static Vector3d operator -(Vector3d a, Vector3d b)
        => new Vector3d(a.x - b.x, a.y - b.y, a.z - b.z);

    public static Vector3d operator *(Vector3d a, double s)
        => new Vector3d(a.x * s, a.y * s, a.z * s);

    public static Vector3d operator *(double s, Vector3d a)
        => new Vector3d(a.x * s, a.y * s, a.z * s);

    public static Vector3d operator /(Vector3d a, double s)
        => new Vector3d(a.x / s, a.y / s, a.z / s);

    public double Magnitude()
        => System.Math.Sqrt(x * x + y * y + z * z);

    public Vector3 ToVector3(float scale = 1f)
        => new Vector3((float)(x * scale), (float)(y * scale), (float)(z * scale));

    public static Vector3d FromVector3(Vector3 v, double scale = 1.0)
        => new Vector3d(v.x / scale, v.y / scale, v.z / scale);
}
