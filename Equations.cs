using System;

namespace CompMath2
{
    public class Equations
    {
        public static (double root, int iters) Chords(Func<double, double> f, Func<double, double> d2f, double a, double b, double eps)
        {
            int iters = 0;
            double fix = (f(a) * d2f(a) > 0) ? a : b;
            double xOld = (fix == a) ? b : a;
            double xNew = xOld;

            do
            {
                xOld = xNew;
                xNew = xOld - (fix - xOld) * f(xOld) / (f(fix) - f(xOld));
                iters++;
            } while (Math.Abs(xNew - xOld) >= eps && Math.Abs(f(xNew)) >= eps);
            return (xNew, iters);
        }

        public static (double root, int iters) Newton(Func<double, double> f, Func<double, double> df, Func<double, double> d2f, double a, double b, double eps)
        {
            int iters = 0;
            double xNew = (f(a) * d2f(a) > 0) ? a : b;
            double xOld;

            do
            {
                xOld = xNew;
                xNew = xOld - f(xOld) / df(xOld);
                iters++;
            } while (Math.Abs(xNew - xOld) >= eps && Math.Abs(f(xNew)) >= eps);
            return (xNew, iters);
        }

        public static (double root, int iters, bool success) Iters(Func<double, double> f, Func<double, double> df, double a, double b, double eps)
        {
            double maxDf = 0;
            double step = (b - a) / 1000;
            for (double x = a; x <= b; x += step)
            {
                maxDf = Math.Max(maxDf, Math.Abs(df(x)));
            }

            int sign = Math.Sign(df(a));
            double lambda = -1.0 / maxDf * sign;
            double phi(double x) => x + lambda * f(x);
            double dphi(double x) => 1 + lambda * df(x);
            double max = 0;
            for (double x = a; x <= b; x += step)
            {
                max = Math.Max(max, Math.Abs(dphi(x)));
            }

            if (max >= 1)
            {
                return (0, 0, false);
            }

            int iters = 0;
            double xNew = (a + b) / 2.0;
            double xOld;

            do
            {
                xOld = xNew;
                xNew = phi(xOld);
                iters++;
            } while (Math.Abs(xNew - xOld) >= eps && iters < 1000);

            return (xNew, iters, true);
        }
    }
}