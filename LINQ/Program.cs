namespace LINQ
{
    class Program
    {
        private static void ExecuteSample(List<ISamples> samples)
        {
            foreach (var sample in samples)
            {
                sample.Samples();
            }
        }

        static void Main(string[] args)
        {
            List<ISamples> samples = new List<ISamples>()
            {
                new BasicLINQ(),
                new ExecutionTypes(), // Immediate and Deferred execution types
                new ObjectExtraction(), // Anonymous and Person class extraction from LINQ
                new GroupBy(),
                new Joining(),
                new LambdaOperator(),
                new LambdaGrouping(),
                new LambdaJoining(),
                new FilterConvertOrdering(),
                new StuffInLINQ()
            };
            ExecuteSample(samples);

        }
    }
}