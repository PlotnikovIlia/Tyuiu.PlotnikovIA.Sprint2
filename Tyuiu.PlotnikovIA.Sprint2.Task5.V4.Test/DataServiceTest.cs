using Tyuiu.PlotnikovIA.Sprint2.Task5.V4.Lib;

namespace Tyuiu.PlotnikovIA.Sprint2.Task5.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidSuitSpades()
        {
            DataService ds = new DataService();
            var res = ds.FindCardSuit(1);
            Assert.AreEqual("пики", res);
        }

        [TestMethod]
        public void ValidSuitClubs()
        {
            DataService ds = new DataService();
            var res = ds.FindCardSuit(2);
            Assert.AreEqual("трефы", res);
        }

        [TestMethod]
        public void ValidSuitDiamonds()
        {
            DataService ds = new DataService();
            var res = ds.FindCardSuit(3);
            Assert.AreEqual("бубны", res);
        }

        [TestMethod]
        public void ValidSuitHearts()
        {
            DataService ds = new DataService();
            var res = ds.FindCardSuit(4);
            Assert.AreEqual("червы", res);
        }

        [TestMethod]
        public void InvalidSuitNumber()
        {
            DataService ds = new DataService();
            var res = ds.FindCardSuit(5);
            Assert.AreEqual("Неверный номер масти", res);
        }
    }
}
