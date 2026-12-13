using Tyuiu.PlotnikovIA.Sprint2.Task2.V15.Lib;

namespace Tyuiu.PlotnikovIA.Sprint2.Task2.V15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #2 | Выполнил: Плотников И. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Оператор if - else                                                *");
            Console.WriteLine("* Задание #2                                                              *");
            Console.WriteLine("* Вариант #15                                                             *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу, которая запрашивает целые значения с клавиатуры     *");
            Console.WriteLine("* и вычисляет находится ли точка с координатами X,Y в заштрихованной      *");
            Console.WriteLine("* области.                                                                *");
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
            var x = Convert.ToInt32(xStr);

            Console.WriteLine("Введите координату Y:");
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

            bool result = ds.CheckDotInShadedArea(x, y);
            Console.WriteLine("Точка с координатами (" + x + ", " + y + ") " + (result ? "попадает" : "не попадает") + " в заштрихованную область.");

            Console.Read();
        }
    }
}