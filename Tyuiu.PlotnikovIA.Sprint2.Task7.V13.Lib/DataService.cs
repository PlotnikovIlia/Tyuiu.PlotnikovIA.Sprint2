using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.PlotnikovIA.Sprint2.Task7.V13.Lib
{
    public class DataService : ISprint2Task7V13
    {
        public bool CheckDotInShadedArea(double x, double y)
        {
            // Проверка условий заштрихованной области
            bool isRightOfYAxis = x >= 0;
            bool isBelowTopLine = y <= 1;
            bool isAboveDiagonal = y >= x - 1;

            // Принадлежность кругу ИЛИ нахождение правее круга
            bool isInCircleOrRight = (x * x + y * y <= 1) || (x >= 1);

            return isRightOfYAxis && isBelowTopLine && isAboveDiagonal && isInCircleOrRight;
        }
    }
}