using Tyuiu.PlotnikovIA.Sprint2.Task1.V18.Lib;

namespace Tyuiu.PlotnikovIA.Sprint2.Task1.V18.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            bool[] expected = { true, true, true, false, true, false };
            bool[] actual = ds.GetLogicOperations(155, 696, 242, 541);

            CollectionAssert.AreEqual(expected, actual);
        }
    }
}
