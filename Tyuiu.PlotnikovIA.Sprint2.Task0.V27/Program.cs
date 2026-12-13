using Tyuiu.PlotnikovIA.Sprint2.Task0.V27.Lib;

namespace Tyuiu.PlotnikovIA.Sprint2.Task0.V27
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #2 | Выполнил: Плотников И. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Операции сравнения                                                *");
            Console.WriteLine("* Задание #0                                                              *");
            Console.WriteLine("* Вариант #27                                                             *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу из операций сравнений                                *");
            Console.WriteLine("* (==, !=, <, >, <=, >=, последовательность не должна нарушаться)         *");
            Console.WriteLine("* и арифметических выражений, которая вернёт массив:                      *");
            Console.WriteLine("* (True, False, True, False, False, True) при x = 1305, y = 275.          *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите x:");
            var xStr = Console.ReadLine();
            if (xStr is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }
            var x = Convert.ToInt32(xStr);

            Console.WriteLine("Введите y:");
            var yStr = Console.ReadLine();
            if (yStr is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }
            var y = Convert.ToInt32(yStr);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            bool[] result = ds.GetCompareOperations(x, y);
            Console.WriteLine("(" + string.Join(", ", result) + ")");

            Console.Read();
        }
    }
}