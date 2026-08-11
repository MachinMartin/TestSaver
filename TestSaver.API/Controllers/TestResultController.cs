using Microsoft.AspNetCore.Mvc;
using TestSaver.API.Entities;
using TestSaver.API.Services;

namespace TestSaver.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestResultsController : ControllerBase
    {
        // The controller only translates HTTP <-> domain. Business rules and storage
        // live in the service, which is the only layer that knows the repository.
        private readonly TestResultService _testResultService;

        public TestResultsController(TestResultService testResultService) {
            _testResultService = testResultService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        {
            var result = await _testResultService.GetByIdAsync(id, ct);

            if (result is null) return NotFound();

            return Ok(result);
        }

        // Creates a new test result.
        [HttpPost]
        public async Task<IActionResult> Create(TestResult result, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _testResultService.CreateAsync(result, ct);

            // TODO: Created() should point to the GET by ID to return the created Test
            // return Created("", result);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // Retrieves all test results, optionally filtered by status.
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] TestStatus? status, CancellationToken ct)
        {
            // TODO: No pagination yet — could be a problem at scale.
            var results = await _testResultService.GetAllAsync(status, ct);

            return Ok(results);
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> Analyze([FromBody] AnalyzeRequest request, CancellationToken ct)
        {
            if (!request.TestResultIds.Any())
                return BadRequest("No test result IDs provided");

            var analysis = await _testResultService.AnalyzeAsync(request.TestResultIds, ct);

            if (analysis is null)
                return NotFound("No matching test results found");

            return Ok(new { analysis });
        }
    }
}
