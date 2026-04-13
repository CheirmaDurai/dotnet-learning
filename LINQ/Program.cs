namespace LINQ
{
    class Program
    {
        static void Main(string[] args)
        {
            var basicLINQ = new BasicLINQ();
            basicLINQ.Samples();

            // Immediate and Deferred execution types
            var executionTypes = new ExecutionTypes();
            executionTypes.Samples();

            // Anonymous and Person class extraction from LINQ
            var objectExtraction = new ObjectExtraction();
            objectExtraction.Samples();

            var groupBy = new GroupBy();
            groupBy.Samples();

            var joining = new Joining();
            joining.Samples();

            var lambdaOperator = new LambdaOperator();
            lambdaOperator.Samples();

            var lambdaGrouping = new LambdaGrouping();
            lambdaGrouping.Samples();

            var lambdaJoining = new LambdaJoining();
            lambdaJoining.Samples();
        }
    }
}