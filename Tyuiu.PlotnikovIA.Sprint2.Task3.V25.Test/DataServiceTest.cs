using Tyuiu.PlotnikovIA.Sprint2.Task3.V25.Lib;

namespace Tyuiu.PlotnikovIA.Sprint2.Task3.V25.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void TestXGreaterThan1()
        {
            DataService ds = new DataService();

            // x = 2 (попадает в x > 1)
            // y = sin(8) + (3/1)^2 = sin(8) + 9 ≈ 0.989358 + 9 = 9.989
            var res = ds.Calculate(2.0);
            Assert.AreEqual(9.989, res, 1e-3);
        }

        [TestMethod]
        public void TestXEqualsZero()
        {
            DataService ds = new DataService();

            // x = 0 (попадает в x = 0)
            // y = 0^2 - cos(0)/(0-3) = 0 - 1/(-3) = 1/3 ≈ 0.333
            var res = ds.Calculate(0.0);
            Assert.AreEqual(0.333, res, 1e-3);
        }

        [TestMethod]
        public void TestMiddleRange()
        {
            DataService ds = new DataService();

            // x = -2 (попадает в -29 < x < 2)
            // y = (1 + 1/4)^-2 = (1.25)^-2 = 1 / 1.5625 = 0.64
            var res = ds.Calculate(-2.0);
            Assert.AreEqual(0.64, res, 1e-3);
        }

        [TestMethod]
        public void TestXLessThanMinus29()
        {
            DataService ds = new DataService();

            // x = -30 (попадает в x < -29)
            // y = -30 + 15 + (12/-30)*(-30) = -15 + 12 = -3
            var res = ds.Calculate(-30.0);
            Assert.AreEqual(-3.0, res, 1e-3);
        }
    }
}