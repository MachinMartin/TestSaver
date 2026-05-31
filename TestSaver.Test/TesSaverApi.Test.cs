using Microsoft.AspNetCore.Mvc;
using TestSaver.API.Controllers;
using TestSaver.API.Entities;

public class TestResultsControllerTests
{
    [Fact]
    public void Create_ShouldReturnBadRequest_WhenTestNameIsMissing()
    {
        var controller = new TestResultsController();

        controller.ModelState.AddModelError("TestName", "Required");

        var result = new TestResult
        {
            SuiteName = "Suite",
            Status = TestStatus.Passed,
            DurationMs = 100,
            ExecutedAt = DateTime.Now
        };

        var response = controller.Create(result);

        Assert.IsType<BadRequestObjectResult>(response);
    }

    [Fact]
    public void Create_And_Get_ShouldWork_ForValidResult()
    {
        var controller = new TestResultsController();

        var result = new TestResult
        {
            TestName = "Test1",
            SuiteName = "Suite",
            Status = TestStatus.Passed,
            DurationMs = 100,
            ExecutedAt = DateTime.Now
        };

        controller.Create(result);
        var response = controller.GetAll(null);

        var okResult = Assert.IsType<OkObjectResult>(response);
        var list = Assert.IsAssignableFrom<List<TestResult>>(okResult.Value);

        Assert.Single(list);
    }
}