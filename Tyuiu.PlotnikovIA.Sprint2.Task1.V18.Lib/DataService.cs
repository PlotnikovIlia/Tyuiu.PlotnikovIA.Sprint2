using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.PlotnikovIA.Sprint2.Task1.V18.Lib
{
    public class DataService : ISprint2Task1V18
    {
        public bool[] GetCompareOperations(int a, int b)
        {
            const int c = 242;
            const int d = 541;

            bool[] result = new bool[6];

            // 1) |   → True
            result[0] = (a < b) | (c > d);

            // 2) &   → True
            result[1] = (a < b) & (c <= d);

            // 3) ||  → True
            result[2] = (a < b) || (c > d);

            // 4) &&  → False
            result[3] = (a > b) && (c < d);

            // 5) !   → True
            result[4] = !(a > b);

            // 6) ^   → False
            result[5] = (a < b) ^ (c <= d);

            return result;
        }
    }
}