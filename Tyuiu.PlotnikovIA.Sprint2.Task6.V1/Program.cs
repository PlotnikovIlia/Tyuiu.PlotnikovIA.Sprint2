using Tyuiu.PlotnikovIA.Sprint2.Task6.V1.Lib;

namespace Tyuiu.PlotnikovIA.Sprint2.Task6.V1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #2 | Выполнил: Плотников И. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Сокращенная форма записи оператора switch                         *");
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Вариант #1                                                              *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* По данному номеру месяца, определите количество дней в этом месяце.     *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите номер месяца (1-12):");
            var mStr = Console.ReadLine();
            if (mStr is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }
            var m = Convert.ToInt32(mStr);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            int days = ds.FindMonthDaysCount(m);
            if (days == 0)
            {
                Console.WriteLine("Некорректный номер месяца. Введите число от 1 до 12.");
            }
            else
            {
                Console.WriteLine($"Количество дней в месяце: {days}");
            }

            Console.Read();
        }
    }
}