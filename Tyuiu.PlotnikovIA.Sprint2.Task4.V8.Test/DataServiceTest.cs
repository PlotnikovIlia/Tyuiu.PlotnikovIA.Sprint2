using Tyuiu.PlotnikovIA.Sprint2.Task4.V8.Lib;

namespace Tyuiu.PlotnikovIA.Sprint2.Task4.V8.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void TestTrueBranch()
        {
            DataService ds = new DataService();

            // x = 6, y = -5
            // Условие: 6 * 2 > -5 + 15  =>  12 > 10 (True)
            // z = (5 + sqrt(0)/216)^6 = 5^6 = 15625
            var res = ds.Calculate(6.0, -5.0);
            Assert.AreEqual(15625.0, res, 1e-3);
        }

        [TestMethod]
        public void TestFalseBranch()
        {
            DataService ds = new DataService();

            // x = 2, y = 1
            // Условие: 2 * 2 > 1 + 15  =>  4 > 16 (False)
            // z = 2*(2^2) + 2*2 - (4 + 6/(1^2)) = 8 + 4 - 10 = 2
            var res = ds.Calculate(2.0, 1.0);
            Assert.AreEqual(2.0, res, 1e-3);
        }
    }
}
