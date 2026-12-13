using Tyuiu.PlotnikovIA.Sprint2.Task4.V8.Lib;

namespace Tyuiu.PlotnikovIA.Sprint2.Task4.V8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #2 | Выполнил: Плотников И. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Тернарный оператор                                                *");
            Console.WriteLine("* Задание #4                                                              *");
            Console.WriteLine("* Вариант #8                                                              *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу, которая вычисляет требуемое значение с              *");
            Console.WriteLine("* использованием тернарного оператора. Пользователь вводит x и y.         *");
            Console.WriteLine("* Ответ округлить до 3 знаков после запятой.                              *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите значение x:");
            var xStr = Console.ReadLine();
            if (xStr is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }
            xStr = xStr.Replace(".", ",");
            var x = Convert.ToDouble(xStr);

            Console.WriteLine("Введите значение y:");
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

            Console.WriteLine(ds.Calculate(x, y));

            Console.Read();
        }
    }
}