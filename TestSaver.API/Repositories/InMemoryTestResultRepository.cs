using TestSaver.API.Entities;

namespace TestSaver.API.Repositories
{
    public class InMemoryTestResultRepository : ITestResultRepository
    {
        private readonly List<TestResult> _testResults = new();
        private readonly object _lock = new(); //?

        public Task<TestResult?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            lock (_lock)
            {
                return Task.FromResult(_testResults.FirstOrDefault(t => t.Id == id));
            }
        }

        public Task<IReadOnlyList<TestResult>> GetAllAsync(TestStatus? status = null, CancellationToken ct = default)
        {
            lock (_lock)
            {
                IReadOnlyList<TestResult> results = status.HasValue
                    ? _testResults.Where(t => t.Status == status.Value).ToList()
                    : _testResults.ToList();

                return Task.FromResult(results);
            }
        }

        public Task<IReadOnlyList<TestResult>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
        {
            var wanted = ids.ToHashSet();

            lock (_lock)
            {
                IReadOnlyList<TestResult> results = _testResults
                    .Where(t => wanted.Contains(t.Id))
                    .ToList();

                return Task.FromResult(results);
            }
        }

        public Task AddAsync(TestResult result, CancellationToken ct = default)
        {
            lock (_lock)
            {
                _testResults.Add(result);
            }

            return Task.CompletedTask;
        }
    }
}