using Tyuiu.PlotnikovIA.Sprint2.Task7.V13.Lib;

namespace Tyuiu.PlotnikovIA.Sprint2.Task7.V13.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidDotInArea()
        {
            DataService ds = new DataService();

            // Внутри области
            Assert.IsTrue(ds.CheckDotInShadedArea(0.5, 0.5));   // Первый квадрант, внутри круга
            Assert.IsTrue(ds.CheckDotInShadedArea(0.5, -0.2));  // Четвертый квадрант, внутри круга
            Assert.IsTrue(ds.CheckDotInShadedArea(1.5, 0.5));   // Правее круга, под линией y=1, над y=x-1
            Assert.IsTrue(ds.CheckDotInShadedArea(0.0, 0.0));   // Начало координат (на границе)
            Assert.IsTrue(ds.CheckDotInShadedArea(1.0, 0.0));   // Точка пересечения круга и прямой
        }

        [TestMethod]
        public void DotOutsideArea()
        {
            DataService ds = new DataService();

            // Снаружи области
            Assert.IsFalse(ds.CheckDotInShadedArea(-0.5, 0.5));  // Левее оси Y
            Assert.IsFalse(ds.CheckDotInShadedArea(0.5, 1.5));   // Выше линии y=1
            Assert.IsFalse(ds.CheckDotInShadedArea(1.5, -0.8));  // Ниже линии y=x-1
            Assert.IsFalse(ds.CheckDotInShadedArea(0.8, 0.8));   // Вне круга, но левее x=1 (верхний левый угол)
            Assert.IsFalse(ds.CheckDotInShadedArea(2.5, 0.5));   // Правее линии y=x-1 пересечения с y=1
        }
    }
}
