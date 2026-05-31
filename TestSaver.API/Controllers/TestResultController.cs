using Microsoft.AspNetCore.Mvc;
using TestSaver.API.Entities;

namespace TestSaver.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestResultsController : ControllerBase
    {
        private static readonly List<TestResult> _testResults = new();
        
        [HttpPost]
        public IActionResult Create(TestResult result)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _testResults.Add(result);
            return Created("", result);
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] TestStatus? status)
        {
            if (status.HasValue)
            {
                var filtered = _testResults
                    .Where(t => t.Status == status.Value)
                    .ToList();

                return Ok(filtered);
            }

            return Ok(_testResults);
        }
    }
}
