namespace TestSaver.API.Entities
{
    public class AnalyzeRequest
    {
        public List<Guid> TestResultIds { get; set; } = new();
    }
}
