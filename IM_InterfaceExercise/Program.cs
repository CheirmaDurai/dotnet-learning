using IM_InterfaceExercise;

class Program
{
    static void Main(string[] args)
    {
        Workflow workflow = new Workflow();
        workflow.AddActivity(new UploadVideo());
        workflow.AddActivity(new WebService());
        workflow.AddActivity(new EmailNotification());
        workflow.AddActivity(new UpdateVideoStatus());
        WorkflowEngine engine = new WorkflowEngine();
        engine.Run(workflow);
    }
}
