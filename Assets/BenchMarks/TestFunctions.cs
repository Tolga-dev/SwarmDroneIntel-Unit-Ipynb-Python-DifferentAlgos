using System;

namespace BenchMarks
{
    public static class TestFunctions
    {
        public enum BenchmarkFunction
        {
            Rastrigin,
            Ackley,
            Sphere,
            Rosenbrock,
            Beale,
            GoldsteinPrice,
            Booth,
            BukinN6,
            Matyas,
            Griewank,
            Himmelblau,
            ThreeHumpCamel,
            Easom,
            CrossInTray,
            Eggholder,
            HolderTable,
            McCormick
        }

        public static double EvaluateFunction(BenchmarkFunction function, double x, double y)
        {
            switch (function)
            {
                case BenchmarkFunction.Rastrigin:
                    return Rastrigin(x,y);
                case BenchmarkFunction.Ackley:
                    return Ackley(x,y);
                case BenchmarkFunction.Sphere:
                    return Sphere(x);
                case BenchmarkFunction.Rosenbrock:
                    return Rosenbrock(x);
                case BenchmarkFunction.Beale:
                    return Beale(x,y);
                case BenchmarkFunction.GoldsteinPrice:
                    return GoldsteinPrice(x,y);
                case BenchmarkFunction.Booth:
                    return Booth(x,y);
                case BenchmarkFunction.BukinN6:
                    return BukinN6(x,y);
                case BenchmarkFunction.Matyas:
                    return Matyas(x,y);
                case BenchmarkFunction.Griewank:
                    return Griewank(x);
                case BenchmarkFunction.Himmelblau:
                    return Himmelblau(x,y);
                case BenchmarkFunction.ThreeHumpCamel:
                    return ThreeHumpCamel(x,y);
                case BenchmarkFunction.Easom:
                    return Easom(x,y);
                case BenchmarkFunction.CrossInTray:
                    return CrossInTray(x,y);
                case BenchmarkFunction.Eggholder:
                    return Eggholder(x,y);
                case BenchmarkFunction.HolderTable:
                    return HolderTable(x,y);
                case BenchmarkFunction.McCormick:
                    return McCormick(x,y);
                default:
                    throw new ArgumentException("Invalid function type.");
            }
        }

        public static double Rastrigin(double x, double y)
        {
            return Math.Pow(x, 2) - 10 * Math.Cos(2 * Math.PI * x)
                + Math.Pow(y, 2) - 10 * Math.Cos(2 * Math.PI * y);
        }

        public static double Ackley(double x, double y)
        {
            return -20 * Math.Exp(-0.2 * Math.Sqrt(0.5 * (x * x + y * y)))
                   - Math.Exp(0.5 * (Math.Cos(2 * Math.PI * x) + Math.Cos(2 * Math.PI * y)))
                   + Math.E + 20;
        }

        public static double Sphere(double x)
        {
            return x * x;
        }

        public static double Rosenbrock(double x)
        {
            return 100 * Math.Pow(x * x - x, 2) + Math.Pow(1 - x, 2);
        }

        public static double Beale(double x, double y)
        {
            return Math.Pow(1.5 - x + x * y, 2) +
                   Math.Pow(2.25 - x + x * y * y, 2) +
                   Math.Pow(2.625 - x + x * y * y * y, 2);
        }

        public static double GoldsteinPrice(double x, double y)
        {
            return (1 + Math.Pow(x + y + 1, 2) * (19 - 14 * x + 3 * x * x - 14 * y + 6 * x * y + 3 * y * y)) *
                   (30 + Math.Pow(2 * x - 3 * y, 2) * (18 - 32 * x + 12 * x * x + 48 * y - 36 * x * y + 27 * y * y));
        }

        public static double Booth(double x, double y)
        {
            return Math.Pow(x + 2 * y - 7, 2) + Math.Pow(2 * x + y - 5, 2);
        }

        public static double BukinN6(double x, double y)
        {
            return 100 * Math.Sqrt(Math.Abs(y - 0.01 * x * x)) + 0.01 * Math.Abs(x + 10);
        }

        public static double Matyas(double x, double y)
        {
            return 0.26 * (x * x + y * y) - 0.48 * x * y;
        }

        public static double Griewank(double x)
        {
            double sum = (x * x) / 4000.0;
            double product = Math.Cos(x / Math.Sqrt(1)); // Since there's only one element, i = 0

            return 1 + sum - product;
        }

        public static double Himmelblau(double x, double y)
        {
            return Math.Pow(x * x + y - 11, 2) + Math.Pow(x + y * y - 7, 2);
        }

        public static double ThreeHumpCamel(double x, double y)
        {
            return 2 * x * x - 1.05 * Math.Pow(x, 4) + Math.Pow(x, 6) / 6 + x * y + y * y;
        }

        public static double Easom(double x, double y)
        {
            return -Math.Cos(x) * Math.Cos(y) *
                   Math.Exp(-((x - Math.PI) * (x - Math.PI) + (y - Math.PI) * (y - Math.PI)));
        }

        public static double CrossInTray(double x, double y)
        {
            return -0.0001 *
                   Math.Pow(
                       Math.Abs(
                           Math.Sin(x) * Math.Sin(y) * Math.Exp(Math.Abs(100 - Math.Sqrt(x * x + y * y) / Math.PI))) +
                       1, 0.1);
        }

        public static double Eggholder(double x, double y)
        {
            return -(y + 47) * Math.Sin(Math.Sqrt(Math.Abs(x / 2 + (y + 47))))
                   - x * Math.Sin(Math.Sqrt(Math.Abs(x - (y + 47))));
        }

        public static double HolderTable(double x, double y)
        {
            return -Math.Abs(Math.Sin(x) * Math.Cos(y) * Math.Exp(Math.Abs(1 - Math.Sqrt(x * x + y * y) / Math.PI)));
        }

        public static double McCormick(double x, double y)
        {
            return Math.Sin(x + y) + Math.Pow(x - y, 2) - 1.5 * x + 2.5 * y + 1;
        }


    }
}