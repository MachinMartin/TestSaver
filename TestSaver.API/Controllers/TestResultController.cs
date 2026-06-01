using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TestSaver.API.Entities;
using TestSaver.API.Services;

namespace TestSaver.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestResultsController : ControllerBase
    {
        private readonly TestAnalysisService _analysisService;

        public TestResultsController(TestAnalysisService analysisService)
        {
            _analysisService = analysisService;
        }

        // Temporary in-memory storage for simplicity purposes
        // Next step would be to replace this with a proper database (Probably no relational)
        private static readonly List<TestResult> _testResults = new();

        // TODO: Create a GetById endpoint
        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var result = _testResults.FirstOrDefault(t => t.Id == id);

            if (result is null)
                return NotFound();

            return Ok(result);
        }

        // Creates a new test result.
        [HttpPost]
        public IActionResult Create(TestResult result)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // If a Failed test arrives without an error message, assign a default value
            // NOTE: this business rule belongs in a service layer (SRP)
            // Left here for simplicity
            if (result.Status == TestStatus.Failed && string.IsNullOrEmpty(result.ErrorMessage))
                result.ErrorMessage = "No error message provided";

            _testResults.Add(result);

            // TODO: Created() should point to the GET by ID to return the created Test.
            // Before:
            // return Created("", result);
            // After:
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        // Retrieves all test results, optionally filtered by status.
        [HttpGet]
        public IActionResult GetAll([FromQuery] TestStatus? status)
        {
            // TODO: No pagination yet — could be a problem at scale.
            if (status.HasValue)
            {
                var filtered = _testResults
                    .Where(t => t.Status == status.Value)
                    .ToList();

                return Ok(filtered);
            }

            return Ok(_testResults);
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> Analyze([FromBody] AnalyzeRequest request)
        {
            if (!request.TestResultIds.Any())
                return BadRequest("No test result IDs provided");

            var results = _testResults
                .Where(t => request.TestResultIds.Contains(t.Id))
                .ToList();

            if (!results.Any())
                return NotFound("No matching test results found");

            string json = JsonSerializer.Serialize(results);
            var analysis = await _analysisService.AnalyzeAsync(json);


            return Ok(new { analysis });
        }

        // Only for testing purposes
        public static void ResetForTesting() => _testResults.Clear();
    }
}
