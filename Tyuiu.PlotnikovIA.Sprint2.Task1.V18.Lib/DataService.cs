using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.PlotnikovIA.Sprint2.Task1.V18.Lib
{
    public class DataService : ISprint2Task1V18
    {
        public bool[] GetLogicOperations(int a, int b, int c, int d)
        {
            bool[] result = new bool[6];

            // 1) |   → True
            result[0] = (a < b) | (c > d);      // true | false = true

            // 2) &   → True
            result[1] = (a < b) & (c != d);     // true & true = true

            // 3) ||  → True
            result[2] = (a > b) || (c < d);     // false || true = true

            // 4) &&  → False
            result[3] = (a < b) && (c > d);     // true && false = false

            // 5) !   → True
            result[4] = !(a > b);               // !false = true

            // 6) ^   → False
            result[5] = (a < b) ^ (c != d);     // true ^ true = false

            return result;
        }
    }
}