using Tyuiu.PlotnikovIA.Sprint2.Task6.V1.Lib;

namespace Tyuiu.PlotnikovIA.Sprint2.Task6.V1.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void Test31Days()
        {
            DataService ds = new DataService();
            // Январь (1)
            Assert.AreEqual(31, ds.FindMonthDaysCount(1));
            // Декабрь (12)
            Assert.AreEqual(31, ds.FindMonthDaysCount(12));
        }

        [TestMethod]
        public void Test30Days()
        {
            DataService ds = new DataService();
            // Апрель (4)
            Assert.AreEqual(30, ds.FindMonthDaysCount(4));
            // Ноябрь (11)
            Assert.AreEqual(30, ds.FindMonthDaysCount(11));
        }

        [TestMethod]
        public void TestFebruary()
        {
            DataService ds = new DataService();
            // Февраль (2) - невисокосный
            Assert.AreEqual(28, ds.FindMonthDaysCount(2));
        }

        [TestMethod]
        public void TestInvalidMonth()
        {
            DataService ds = new DataService();
            // Некорректный месяц
            Assert.AreEqual(0, ds.FindMonthDaysCount(13));
        }
    }
}