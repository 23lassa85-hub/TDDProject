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
            double sum = 0;
            for (int i = 0; i < Count; i++)
                sum += Values[i];
            return sum / Count;
        }
        public double StdDev()
        {
            double avg = Average();
            double sum = 0;
            for (int i = 0; i < Count; i++)
                sum += (Values[i] - avg) * (Values[i] - avg);
            return Sqrt(sum / Count);
        }
        static double Sqrt(double x)
        {
            if (x <= 0) return 0;
            double r = x;
            for (int i = 0; i < 100; i++)
                r = (r + x / r) / 2;
            return r;
        }
    }
}
