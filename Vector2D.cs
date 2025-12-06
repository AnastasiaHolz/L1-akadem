using System;

public class Vector2D
{
    private double x;
    private double y;

    public Vector2D()
    {
        x = 0;
        y = 0;
    }

    public Vector2D(double x, double y)
    {
        this.x = x;
        this.y = y;
    }

    public double X => x;
    public double Y => y;

    public double Radius => Math.Sqrt(x * x + y * y);
    public double Angle => Math.Atan2(y, x); // φ в радіанах
}
