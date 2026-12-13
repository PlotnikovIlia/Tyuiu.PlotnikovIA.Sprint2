using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.PlotnikovIA.Sprint2.Task5.V4.Lib
{
    public class DataService : ISprint2Task5V4
    {
        public string FindCardSuit(int m)
        {
            switch (m)
            {
                case 1:
                    return "пики";
                case 2:
                    return "трефы";
                case 3:
                    return "бубны";
                case 4:
                    return "червы";
                default:
                    return "Неверный номер масти";
            }
        }
    }
}