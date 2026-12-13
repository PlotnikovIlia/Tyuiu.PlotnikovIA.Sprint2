using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.PlotnikovIA.Sprint2.Task3.V25.Lib
{
    public class DataService : ISprint2Task3V25
    {
        public double Calculate(double x)
        {
            double y = 0;

            // 1. Если x > 1
            if (x > 1)
            {
                y = Math.Sin(Math.Pow(x, 3)) + Math.Pow((x + 1) / (x - 1), x);
            }
            else
            {
                // 2. Если x = 0
                if (x == 0)
                {
                    y = Math.Pow(x, 2) - (Math.Cos(Math.Pow(x, 3)) / (x - 3));
                }
                else
                {
                    // 3. Если -29 < x < 2
                    if (x > -29 && x < 2)
                    {
                        y = Math.Pow(1 + (1 / Math.Pow(x, 2)), x);
                    }
                    // 4. Если x < -29 (и все остальные случаи)
                    else
                    {
                        y = x + 15 + (12 / x) * x;
                    }
                }
            }

            return Math.Round(y, 3);
        }
    }
}