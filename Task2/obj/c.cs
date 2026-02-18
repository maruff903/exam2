using System;

struct Point
{
    public double X;
    public double Y;

    public Point(double x, double y)
    {
        X = x;
        Y = y;
    }

    // Без Point other
    public double DistanceTo(double x2, double y2)
    {
        double dx = X - x2;
        double dy = Y - y2;

        return Math.Sqrt(dx * dx + dy * dy);
    }
}

class Program
{
    static void Main()
    {
        Point p1 = new Point(0, 0);

        Console.WriteLine(p1.DistanceTo(3, 4)); // masofai baini 2 nuqta
    }
}