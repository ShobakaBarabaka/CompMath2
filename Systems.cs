using System;

namespace CompMath2
{
    public class Systems
    {
        public static (double x, double y, int iters) Newton(
            Func<double, double, double> F1, Func<double, double, double> F2,
            Func<double, double, double> dF1dx, Func<double, double, double> dF1dy,
            Func<double, double, double> dF2dx, Func<double, double, double> dF2dy,
            double x0, double y0, double eps)
        {
            double curX = x0, curY = y0;
            double prevX, prevY;
            int iters = 0;

            do
            {
                prevX = curX;
                prevY = curY;

                double f1 = F1(prevX, prevY);
                double f2 = F2(prevX, prevY);
                double j11 = dF1dx(prevX, prevY);
                double j12 = dF1dy(prevX, prevY);
                double j21 = dF2dx(prevX, prevY);
                double j22 = dF2dy(prevX, prevY);

                double det = j11 * j22 - j12 * j21;

                if (Math.Abs(det) < 1e-9) break;

                double dx = -(f1 * j22 - f2 * j12) / det;
                double dy = -(j11 * f2 - j21 * f1) / det;

                curX = prevX + dx;
                curY = prevY + dy;
                iters++;

            } while ((Math.Abs(curX - prevX) >= eps || Math.Abs(curY - prevY) >= eps) && iters < 100);

            return (curX, curY, iters);
        }
    }
}