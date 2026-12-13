using Tyuiu.PlotnikovIA.Sprint2.Task2.V15.Lib;

namespace Tyuiu.PlotnikovIA.Sprint2.Task2.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            // Точки внутри области
            Assert.IsTrue(ds.CheckDotInShadedArea(3, 3));   // Верхнее левое крыло
            Assert.IsTrue(ds.CheckDotInShadedArea(10, 4));  // Центральная часть
            Assert.IsTrue(ds.CheckDotInShadedArea(1, 5));   // Левый край
            Assert.IsTrue(ds.CheckDotInShadedArea(5, 10));  // Левая ножка
            Assert.IsTrue(ds.CheckDotInShadedArea(12, 12)); // Правая ножка
            Assert.IsTrue(ds.CheckDotInShadedArea(1, 13));  // Самый левый нижний угол

            // Точки снаружи области
            Assert.IsFalse(ds.CheckDotInShadedArea(1, 3));   // Левее верхнего крыла
            Assert.IsFalse(ds.CheckDotInShadedArea(5, 3));   // Пробел между крыльями
            Assert.IsFalse(ds.CheckDotInShadedArea(1, 7));   // Левее основной части
            Assert.IsFalse(ds.CheckDotInShadedArea(8, 10));  // Между ножками
            Assert.IsFalse(ds.CheckDotInShadedArea(3, 13));  // Пустое место внизу
        }
    }
}
