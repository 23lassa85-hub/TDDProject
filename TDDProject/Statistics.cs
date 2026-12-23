namespace TDDProject
{
    public class Statistics
    {
        public int Count { get; set; }
        public double[] Values { get; set; }
        public Statistics(double[] values)
        {
            this.Values = values;
            this.Count = values.Length;
        }
        public double Average()
        {
            return 0;
        }
        public double StdDev()
        {
            return 0;
        }
    }
}
