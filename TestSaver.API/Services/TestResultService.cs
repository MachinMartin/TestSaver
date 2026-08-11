using System.Text.Json;
using TestSaver.API.Entities;
using TestSaver.API.Repositories;

namespace TestSaver.API.Services
{
    /// <summary>
    /// Business rules and orchestration for test results. The controller only maps
    /// HTTP in and out; the repository only stores. Everything in between lives here.
    /// </summary>
    public class TestResultService
    {
        private readonly ITestResultRepository _repository;

        // TestAnalysisService is the AI provider client — the service layer decides
        // *what* to send it, the client only knows how to talk to Groq.
        private readonly TestAnalysisService _analysisService;

        public TestResultService(ITestResultRepository repository, TestAnalysisService analysisService)
        {
            _repository = repository;
            _analysisService = analysisService;
        }

        //Get By Id
        public Task<TestResult?> GetByIdAsync(Guid id, CancellationToken ct = default)
            => _repository.GetByIdAsync(id, ct);

        //Get All 
        /* status == null means "no filter" */
        public Task<IReadOnlyList<TestResult>> GetAllAsync(TestStatus? status = null, CancellationToken ct = default)
            => _repository.GetAllAsync(status, ct);

        //Create
        public async Task<TestResult> CreateAsync(TestResult result, CancellationToken ct = default)
        {
            // Business rule: a Failed test must always carry an error message so it can
            // be analyzed later, even if the caller did not provide one.
            if (result.Status == TestStatus.Failed && string.IsNullOrEmpty(result.ErrorMessage))
                result.ErrorMessage = "No error message provided";

            await _repository.AddAsync(result, ct);

            return result;
        }

        /// <summary>
        /// Analyzes the given test results. Returns null when none of the ids match,
        /// so the caller can decide the HTTP response.
        /// </summary>
        public async Task<string?> AnalyzeAsync(IEnumerable<Guid> testResultIds, CancellationToken ct = default)
        {
            var results = await _repository.GetByIdsAsync(testResultIds, ct);

            if (!results.Any())
                return null;

            var json = JsonSerializer.Serialize(results);

            return await _analysisService.AnalyzeAsync(json);
        }
    }
}