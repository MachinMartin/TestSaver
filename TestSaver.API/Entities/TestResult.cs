using System.ComponentModel.DataAnnotations;

namespace TestSaver.API.Entities
{
    public class TestResult
    {
        [Required(ErrorMessage = "Missing Test Name")]
        public string TestName { get; set; }
        [Required(ErrorMessage = "Missing Suite Name")]
        public string SuiteName { get; set; }
        [Required(ErrorMessage = "Missing Status")]
        public TestStatus Status { get; set; }
        public int DurationMs { get; set; }
        public string? ErrorMessage { get; set; }
        [Required(ErrorMessage = "Missing Date")]
        public DateTime ExecutedAt { get; set; }
    }

    public enum TestStatus
    {
        Passed,
        Failed,
        Skipped
    }
}
