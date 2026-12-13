using Tyuiu.PlotnikovIA.Sprint2.Task1.V18.Lib;

namespace Tyuiu.PlotnikovIA.Sprint2.Task1.V18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #2 | Выполнил: Плотников И. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Операции сравнения и логические операции                          *");
            Console.WriteLine("* Задание #0                                                              *");
            Console.WriteLine("* Вариант #18                                                             *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу из операций сравнений                                *");
            Console.WriteLine("* (==, !=, <, >, <=, >=) и логических операций (|, &, ||, &&, !, ^)       *");
            Console.WriteLine("* и арифметических выражений, которая вернёт массив:                      *");
            Console.WriteLine("* (True, True, True, False, True, False)                                  *");
            Console.WriteLine("* при a = 155, b = 696, c = 242, d = 541.                                 *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите a:");
            var aStr = Console.ReadLine();
            if (aStr is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }
            var a = Convert.ToInt32(aStr);

            Console.WriteLine("Введите b:");
            var bStr = Console.ReadLine();
            if (bStr is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }
            var b = Convert.ToInt32(bStr);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            bool[] result = ds.GetCompareOperations(a, b);
            Console.WriteLine("(" + string.Join(", ", result) + ")");

            Console.Read();
        }
    }
}