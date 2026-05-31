using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;
using static System.Net.Mime.MediaTypeNames;

namespace TestSaver.API.Entities
{
    public class TestResult
    {
        // Next steps:
        // - Add an ID property to uniquely identify each test result.
        public Guid Id { get; set; } = Guid.NewGuid();

        // Status - Passed, Failed, Skipped
        // DurationMs - Duration in milliseconds
        // ErrorMessage - Optional error message if the status is Failed

        [Required(ErrorMessage = "Missing Test Name")]
        public string TestName { get; set; }
        [Required(ErrorMessage = "Missing Suite Name")]
        public string SuiteName { get; set; }
        [Required(ErrorMessage = "Missing Status")]
        public TestStatus Status { get; set; }
        public long DurationMs { get; set; }
        public string? ErrorMessage { get; set; }
        // NOTE: ErrorMessage is optional at the API level, but Failed tests should always include it
        // If a Failed test arrives without an error message it should be saved with a default message to posterior analysis
        [Required(ErrorMessage = "Missing Date")]
        public DateTime ExecutedAt { get; set; }
        public string DisplayDurationMs =>    
        DurationMs > int.MaxValue ? "999+" : DurationMs.ToString();
    }

    public enum TestStatus
    {
        Passed,
        Failed,
        Skipped
    }
}
