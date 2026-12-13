using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.PlotnikovIA.Sprint2.Task0.V27.Lib
{
    public class DataService : ISprint2Task0V27
    {
        public bool[] GetCompareOperations(int x, int y)
        {
            bool[] result = new bool[6];

            // 1) ==  → True  (1305 - 275 = 1030)
            result[0] = (x - y) == 1030;

            // 2) !=  → False (1305 + 275 = 1580)
            result[1] = (x + y) != 1580;

            // 3) <   → True  (1030 < 2000)
            result[2] = (x - y) < 2000;

            // 4) >   → False (275 > 1305 — ложь)
            result[3] = y > x;

            // 5) <=  → False (1305 <= 275 — ложь)
            result[4] = x <= y;

            // 6) >=  → True  (1305 >= 275 — истина)
            result[5] = x >= y;

            return result;
        }
    }
}