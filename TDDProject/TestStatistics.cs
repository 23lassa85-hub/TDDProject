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
        [TestMethod]
        public void AverageNegativeTest()
        {
            Statistics s = new Statistics(new double[] { -4.0, 2.0, -1.0 });
            Assert.AreEqual(-1.0, s.Average(), 0.001);
        }
        [TestMethod]
        public void AverageSingleTest()
        {
            Statistics s = new Statistics(new double[] { 7.25 });
            Assert.AreEqual(7.25, s.Average(), 0.001);
        }
        [TestMethod]
        public void StdDevEqualTest()
        {
            Statistics s = new Statistics(new double[] { 5.0, 5.0, 5.0 });
            Assert.AreEqual(0.0, s.StdDev(), 0.001);
        }
        [TestMethod]
        public void StdDevSingleTest()
        {
            Statistics s = new Statistics(new double[] { 12.5 });
            Assert.AreEqual(0.0, s.StdDev(), 0.001);
        }
        [TestMethod]
        public void StdDevNegativeValuesTest()
        {
            Statistics s = new Statistics(new double[] { -4, -4, 4, 4 });
            Assert.AreEqual(4.0, s.StdDev(), 0.001);
        }
        [TestMethod]
        public void StdDevCommonTest()
        {
            Statistics s = new Statistics(new double[] { 1, 2, 3, 4, 5 });
            Assert.AreEqual(1.414, s.StdDev(), 0.001);
        }
        [TestMethod]
        public void StdDevDecimalTest()
        {
            Statistics s = new Statistics(new double[] { 0.5, 1.5, 0.5, 1.5 });
            Assert.AreEqual(0.5, s.StdDev(), 0.001);
        }
        [TestMethod]
        public void StdDevBigValuesTest()
        {
            Statistics s = new Statistics(new double[] { 100, 200 });
            Assert.AreEqual(50.0, s.StdDev(), 0.001);
        }
    }
}
