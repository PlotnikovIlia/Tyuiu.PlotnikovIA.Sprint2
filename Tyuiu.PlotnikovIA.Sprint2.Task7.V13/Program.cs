using Tyuiu.PlotnikovIA.Sprint2.Task7.V13.Lib;

namespace Tyuiu.PlotnikovIA.Sprint2.Task7.V13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #2 | Выполнил: Плотников И. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Логические выражения                                              *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #13                                                             *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу, которая запрашивает исходные данные (вещественные   *");
            Console.WriteLine("* значения) и вычисляет, находится ли точка с координатами X,Y            *");
            Console.WriteLine("* в заштрихованной области.                                               *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите координату X:");
            var xStr = Console.ReadLine();
            if (xStr is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }
            xStr = xStr.Replace(".", ",");
            var x = Convert.ToDouble(xStr);

            Console.WriteLine("Введите координату Y:");
            var yStr = Console.ReadLine();
            if (yStr is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }
            yStr = yStr.Replace(".", ",");
            var y = Convert.ToDouble(yStr);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            bool result = ds.CheckDotInShadedArea(x, y);
            Console.WriteLine("Точка с координатами (" + x + ", " + y + ") " + (result ? "попадает" : "не попадает") + " в заштрихованную область.");

            Console.Read();
        }
    }
}