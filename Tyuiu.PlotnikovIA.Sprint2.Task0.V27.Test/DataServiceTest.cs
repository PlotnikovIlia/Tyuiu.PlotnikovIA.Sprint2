using Tyuiu.PlotnikovIA.Sprint2.Task0.V27.Lib;

namespace Tyuiu.PlotnikovIA.Sprint2.Task0.V27.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            bool[] expected = { true, false, true, false, false, true };
            bool[] actual = ds.GetCompareOperations(1305, 275);

            CollectionAssert.AreEqual(expected, actual);
        }
    }
}