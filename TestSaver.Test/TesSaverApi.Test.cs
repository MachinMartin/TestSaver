using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using TestSaver.API.Controllers;
using TestSaver.API.Entities;
using TestSaver.API.Repositories;
using TestSaver.API.Services;

public class TestSaverTests
{

    public class TestResultsControllerTests
    {
        private readonly TestResultsController _controller;
        public TestResultsControllerTests()
        {
            _controller = new TestResultsController(TestHelpers.BuildService(new InMemoryTestResultRepository()));
        }

        // Arrange, Act, Assert (AAA) pattern

        [Fact]
        public async Task Create_ShouldReturnBadRequest_WhenTestNameIsMissing()
        {
            // Arrange
            _controller.ModelState.AddModelError("TestName", "Required");
            var result = TestHelpers.NewResult("Test1");
            // Act
            var response = await _controller.Create(result, CancellationToken.None);
            // Assert
            Assert.IsType<BadRequestObjectResult>(response);
        }

        [Fact]
        public async Task Create_And_Get_ShouldWork_ForValidResult()
        {
            // Arrange
            var result = TestHelpers.NewResult("Test1");
            // Act
            await _controller.Create(result, CancellationToken.None);
            var response = await _controller.GetAll(null, CancellationToken.None);
            // Assert
            var okResult = Assert.IsType<OkObjectResult>(response);
            var list = Assert.IsAssignableFrom<IReadOnlyList<TestResult>>(okResult.Value);
            Assert.Single(list);
        }
        [Fact]
        public async Task GetById_ShouldReturnNotFound_WhenIdDoesNotExist()
        {
            var response = await _controller.GetById(Guid.NewGuid(), CancellationToken.None);

            Assert.IsType<NotFoundResult>(response);
        }
    }
    public class TestResultServiceTests
    {
        private readonly InMemoryTestResultRepository _repository = new();
        private readonly TestResultService _service;

        public TestResultServiceTests()
        {
            _service = TestHelpers.BuildService(_repository);
        }

        [Fact]
        public async Task CreateAsync_ShouldAssignDefaultErrorMessage_WhenFailedTestHasNone()
        {
            // Arrange
            var result = TestHelpers.NewResult("Failing", TestStatus.Failed);

            // Act
            var created = await _service.CreateAsync(result);

            // Assert
            Assert.Equal("No error message provided", created.ErrorMessage);
        }

        [Fact]
        public async Task CreateAsync_ShouldKeepErrorMessage_WhenProvided()
        {
            var result = TestHelpers.NewResult("Failing", TestStatus.Failed);
            result.ErrorMessage = "Timeout waiting for element";

            var created = await _service.CreateAsync(result);

            Assert.Equal("Timeout waiting for element", created.ErrorMessage);
        }

        [Fact]
        public async Task AnalyzeAsync_ShouldReturnNull_WhenNoIdsMatch()
        {
            // No AI call happens, so no network access is needed for this path.
            var analysis = await _service.AnalyzeAsync(new[] { Guid.NewGuid() });

            Assert.Null(analysis);
        }

        [Fact]
        public async Task GetAllAsync_ShouldFilterByStatus()
        {
            await _service.CreateAsync(TestHelpers.NewResult("Ok", TestStatus.Passed));
            await _service.CreateAsync(TestHelpers.NewResult("Bad", TestStatus.Failed));

            var failed = await _service.GetAllAsync(TestStatus.Failed);

            Assert.Equal("Bad", Assert.Single(failed).TestName);
        }
    }

    public class InMemoryTestResultRepositoryTests
    {
        [Fact]
        public async Task GetAllAsync_ShouldPreserveInsertionOrder()
        {
            // ConcurrentDictionary has no inherent ordering, so this guards the sequence number.
            var repository = new InMemoryTestResultRepository();
            var names = new[] { "First", "Second", "Third" };

            foreach (var name in names)
                await repository.AddAsync(TestHelpers.NewResult(name));

            var all = await repository.GetAllAsync();

            Assert.Equal(names, all.Select(t => t.TestName));
        }

        [Fact]
        public async Task AddAsync_ShouldHandleConcurrentWriters()
        {
            // Arrange
            var repository = new InMemoryTestResultRepository();

            // Act — 500 writers hitting the same store at once
            await Task.WhenAll(Enumerable.Range(0, 500).Select(i =>
                Task.Run(() => repository.AddAsync(TestHelpers.NewResult($"Test{i}")))));

            // Assert
            var all = await repository.GetAllAsync();
            Assert.Equal(500, all.Count);
        }
    }

    internal static class TestHelpers
    {
        public static TestResultService BuildService(ITestResultRepository repository)
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["Groq:ApiKey"] = "test-key" })
                .Build();

            return new TestResultService(repository, new TestAnalysisService(config));
        }

        public static TestResult NewResult(string testName, TestStatus status = TestStatus.Passed) => new()
        {
            TestName = testName,
            SuiteName = "Suite",
            Status = status,
            DurationMs = 100,
            ExecutedAt = DateTime.Now
        };
    }
}