using System;
using System.Globalization;
using System.IO;

namespace CodingTask
{
    public class Point
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Point(double x, double y)
        {
            X = x;
            Y = y;
        }

        public double DistanceTo(Point other)
        {
            return Math.Sqrt(Math.Pow(other.X - X, 2) + Math.Pow(other.Y - Y, 2));
        }

        public override string ToString() => $"{X.ToString(CultureInfo.InvariantCulture)},{Y.ToString(CultureInfo.InvariantCulture)}";
    }

    public class Triangle
    {
        public Point A { get; }
        public Point B { get; }
        public Point C { get; }

        public Triangle(Point a, Point b, Point c)
        {
            ArgumentNullException.ThrowIfNull(a);
            ArgumentNullException.ThrowIfNull(b);
            ArgumentNullException.ThrowIfNull(c);

            double area = Math.Abs(a.X * (b.Y - c.Y) + b.X * (c.Y - a.Y) + c.X * (a.Y - b.Y)) / 2.0;
            if (area < 1e-9)
                throw new ArgumentException("Points at one line - no triangle here");

            A = a; B = b; C = c;
        }

        public double GetPerimeter()
        {
            return A.DistanceTo(B) + B.DistanceTo(C) + C.DistanceTo(A);
        }

        public double GetArea()
        {
            double a = A.DistanceTo(B);
            double b = B.DistanceTo(C);
            double c = C.DistanceTo(A);
            double p = GetPerimeter() / 2.0;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }

        public double GetInradius()
        {
            double p = GetPerimeter() / 2.0;
            return GetArea() / p;
        }

        public double GetOutradius()
        {
            double a = A.DistanceTo(B);
            double b = B.DistanceTo(C);
            double c = C.DistanceTo(A);
            return (a * b * c) / (4.0 * GetArea());
        }

        public static Triangle Parse(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) throw new ArgumentException("Empty string");
            string[] parts = s.Split(';');
            if (parts.Length != 3) throw new FormatException("Three points required");

            Point p1 = ParsePoint(parts[0]);
            Point p2 = ParsePoint(parts[1]);
            Point p3 = ParsePoint(parts[2]);
            return new Triangle(p1, p2, p3);
        }

        private static Point ParsePoint(string ptStr)
        {
            string[] coords = ptStr.Split(',');
            if (coords.Length != 2) throw new FormatException("Incorrect point coordinate format");
            double x = double.Parse(coords[0], CultureInfo.InvariantCulture);
            double y = double.Parse(coords[1], CultureInfo.InvariantCulture);
            return new Point(x, y);
        }

        public override string ToString() => $"{A};{B};{C}";
    }

    public class TaskClass
    {
        public static int Main()
        {
            try
            {
                Console.WriteLine("Enter triangle coordinates as follows 'x1,y1;x2,y2;x3,y3'");
                string input = Console.ReadLine();
                Triangle t = Triangle.Parse(input);

                Console.WriteLine($"\nNew triangle: {t}");
                Console.WriteLine($"Perimeter: {t.GetPerimeter():F4}");
                Console.WriteLine($"Square: {t.GetArea():F4}");
                Console.WriteLine($"Inner circle radius = {t.GetInradius():F4}");
                Console.WriteLine($"Outer circle radius = {t.GetOutradius():F4}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Input error - {ex.Message}");
            }

            return 0;
        }
    }
}