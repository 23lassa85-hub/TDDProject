namespace TDDProject
{
    [TestClass]
    public class TestStatistics
    {
        [TestMethod]
        public void AverageTest()
        {
            Statistics s = new Statistics(new double[] { 2, 2, 6, 6 });
            Assert.AreEqual(4.0, s.Average(), 0.001);
        }
        [TestMethod]
        public void AverageCommonTest()
        {
            Statistics s = new Statistics(new double[] { 2.5, 3.5, 6.0 });
            Assert.AreEqual(4.0, s.Average(), 0.001);
        }
        [TestMethod]
        public void StdDevExactTest()
        {
            Statistics s = new Statistics(new double[] { 2, 2, 6, 6 });
            Assert.AreEqual(2.0, s.StdDev(), 0.001);
        }
        [TestMethod]
        public void StdDevExactTest2()
        {
            Statistics s = new Statistics(new double[] { 1, 1, 7, 7 });
            Assert.AreEqual(3.0, s.StdDev(), 0.001);
        }
    }
}
