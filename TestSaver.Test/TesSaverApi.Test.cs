using Microsoft.AspNetCore.Mvc;
using TestSaver.API.Controllers;
using TestSaver.API.Entities;

public class TestResultsControllerTests
{
    //TODO: add reset method to clear the static list before each test
    private readonly TestResultsController _controller;
    public TestResultsControllerTests()
    {
        TestResultsController.ResetForTesting();
        _controller = new TestResultsController();
    }

    // Arrange, Act, Assert (AAA) pattern

    [Fact]
    public void Create_ShouldReturnBadRequest_WhenTestNameIsMissing()
    {
        // Arrange
        _controller.ModelState.AddModelError("TestName", "Required");
        var result = new TestResult
        {
            SuiteName = "Suite",
            Status = TestStatus.Passed,
            DurationMs = 100,
            ExecutedAt = DateTime.Now
        };
        // Act
        var response = _controller.Create(result);
        // Assert
        Assert.IsType<BadRequestObjectResult>(response);
    }

    [Fact]
    public void Create_And_Get_ShouldWork_ForValidResult()
    {
        // Arrange
        var result = new TestResult
        {
            TestName = "Test1",
            SuiteName = "Suite",
            Status = TestStatus.Passed,
            DurationMs = 100,
            ExecutedAt = DateTime.Now
        };
        // Act
        _controller.Create(result);
        var response = _controller.GetAll(null);
        // Assert
        var okResult = Assert.IsType<OkObjectResult>(response);
        var list = Assert.IsAssignableFrom<List<TestResult>>(okResult.Value);
        Assert.Single(list);
    }
}