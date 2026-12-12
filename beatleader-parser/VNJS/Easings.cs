using System;

namespace beatleader_parser.VNJS;

// Copied from https://github.com/AllPoland/ArcViewer/blob/eab5c898b797d3ff4645a760abda3a485efaa48d/Assets/__Scripts/Utilities/Easings.cs (with permission)
public class Easings
{
    public static class Sine
    {
        public static double In(double x)
        {
            return 1 - Math.Cos((x * Math.PI) / 2);
        }

        public static double Out(double x)
        {
            return Math.Sin((x * Math.PI) / 2);
        }

        public static double InOut(double x)
        {
            return -(Math.Cos(Math.PI * x) - 1) / 2;
        }
    }

    public static class Quad
    {
        public static double In(double x)
        {
            return x * x;
        }

        public static double Out(double x)
        {
            return 1 - (1 - x) * (1 - x);
        }

        public static double InOut(double x)
        {
            return x < 0.5 ? 2 * x * x : 1 - Math.Pow(-2 * x + 2, 2) / 2;
        }
    }

    public static class Cubic
    {
        public static double In(double x)
        {
            return x * x * x;
        }

        public static double Out(double x)
        {
            return 1 - Math.Pow(1 - x, 3);
        }

        public static double InOut(double x)
        {
            return x < 0.5 ? 4 * x * x * x : 1 - Math.Pow(-2 * x + 2, 3) / 2;
        }
    }

    public static class Quart
    {
        public static double In(double x)
        {
            return x * x * x * x;
        }

        public static double Out(double x)
        {
            return 1 - Math.Pow(1 - x, 4);
        }

        public static double InOut(double x)
        {
            return x < 0.5 ? 8 * x * x * x * x : 1 - Math.Pow(-2 * x + 2, 4) / 2;
        }
    }

    public static class Quint
    {
        public static double In(double x)
        {
            return x * x * x * x * x;
        }

        public static double Out(double x)
        {
            return 1 - Math.Pow(1 - x, 5);
        }

        public static double InOut(double x)
        {
            return x < 0.5f ? 16 * x * x * x * x * x : 1 - Math.Pow(-2 * x + 2, 5) / 2;
        }
    }

    public static class Expo
    {
        public static double In(double x)
        {
            return x == 0 ? 0 : Math.Pow(2, 10 * x - 10);
        }

        public static double Out(double x)
        {
            return x == 1 ? 1 : 1 - Math.Pow(2, -10 * x);
        }

        public static double InOut(double x)
        {
            return x == 0
                ? 0
                : x == 1
                ? 1
                : x < 0.5
                ? Math.Pow(2, 20 * x - 10) / 2
                : (2 - Math.Pow(2, -20 * x + 10)) / 2;
        }
    }

    public static class Circ
    {
        public static double In(double x)
        {
            return 1 - Math.Sqrt(1 - Math.Pow(x, 2));
        }

        public static double Out(double x)
        {
            return Math.Sqrt(1 - Math.Pow(x - 1, 2));
        }

        public static double InOut(double x)
        {
            return x < 0.5
                ? (1 - Math.Sqrt(1 - Math.Pow(2 * x, 2))) / 2
                : (Math.Sqrt(1 - Math.Pow(-2 * x + 2, 2)) + 1) / 2;
        }
    }

    public static class Back
    {
        private const double c1 = 1.70158f;
        private const double c2 = c1 * 1.525f;
        private const double c3 = c1 + 1f;

        public static double In(double x)
        {
            return c3 * x * x * x - c1 * x * x;
        }

        public static double Out(double x)
        {
            return 1 + c3 * Math.Pow(x - 1, 3) + c1 * Math.Pow(x - 1, 2);
        }

        public static double InOut(double x)
        {
            return x < 0.5
                ? (Math.Pow(2 * x, 2) * ((c2 + 1) * 2 * x - c2)) / 2
                : (Math.Pow(2 * x - 2, 2) * ((c2 + 1) * (x * 2 - 2) + c2) + 2) / 2;
        }
    }

    public static class Elastic
    {
        private const double c4 = (2 * Math.PI) / 3;
        private const double c5 = (2 * Math.PI) / 4.5f;

        public static double In(double x)
        {
            return x == 0
                ? 0
                : x == 1
                ? 1
                : -Math.Pow(2, 10 * x - 10) * Math.Sin((x * 10 - 10.75f) * c4);
        }

        public static double Out(double x)
        {
            return x == 0
                ? 0
                : x == 1
                ? 1
                : Math.Pow(2, -10 * x) * Math.Sin((x * 10 - 0.75f) * c4) + 1;
        }

        public static double InOut(double x)
        {
            return x == 0
                ? 0
                : x == 1
                ? 1
                : x < 0.5
                ? -(Math.Pow(2, 20 * x - 10) * Math.Sin((20 * x - 11.125f) * c5)) / 2
                : (Math.Pow(2, -20 * x + 10) * Math.Sin((20 * x - 11.125f) * c5)) / 2 + 1;
        }
    }

    public static class Bounce
    {
        private const double n1 = 7.5625f;
        private const double d1 = 2.75f;

        public static double In(double x)
        {
            return 1 - Out(1 - x);
        }

        public static double Out(double x)
        {
            if (x < 1 / d1)
            {
                return n1 * x * x;
            }
            else if (x < 2 / d1)
            {
                return n1 * (x -= 1.5f / d1) * x + 0.75f;
            }
            else if (x < 2.5 / d1)
            {
                return n1 * (x -= 2.25f / d1) * x + 0.9375f;
            }
            else
            {
                return n1 * (x -= 2.625f / d1) * x + 0.984375f;
            }
        }

        public static double InOut(double x)
        {
            return x < 0.5
                ? (1 - Out(1 - 2 * x)) / 2
                : (1 + Out(2 * x - 1)) / 2;
        }
    }
}
