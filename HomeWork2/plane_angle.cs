namespace Hw2;

public readonly record struct Point(double X, double Y, double Z)
{
    public static Point operator -(Point a, Point b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    public double Dot(Point other) => X * other.X + Y * other.Y + Z * other.Z;
    public Point Cross(Point other) => new(
        Y * other.Z - Z * other.Y, Z * other.X - X * other.Z, X * other.Y - Y * other.X);
    public double Absolute() => Math.Sqrt(Dot(this));
}

public static class Geometry
{
    public static double PlaneAngle(Point a, Point b, Point c, Point d)
    {
        Point bc = c - b;
        Point x = (b - a).Cross(bc);
        Point y = bc.Cross(d - c);
        double denominator = x.Absolute() * y.Absolute();
        if (denominator == 0)
            throw new ArgumentException("Три точки одной из плоскостей лежат на одной прямой.");
        double cosine = Math.Clamp(x.Dot(y) / denominator, -1, 1);
        return Math.Acos(cosine) * 180 / Math.PI;
    }
}
