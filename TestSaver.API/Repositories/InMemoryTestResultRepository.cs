using System.Collections.Concurrent;
using TestSaver.API.Entities;

namespace TestSaver.API.Repositories
{
    public class InMemoryTestResultRepository : ITestResultRepository
    {
        // ConcurrentDictionary instead of List + lock: lookups by Id are O(1) and reads
        // never block writes. Enumerating .Values gives a moment-in-time snapshot, so
        // GetAll/GetByIds are safe while other requests are adding results.
        private readonly ConcurrentDictionary<Guid, Entry> _testResults = new();

        // ConcurrentDictionary does not guarantee any order, so we keep the insertion
        // order the previous List gave us with a monotonic sequence number.
        private long _sequence;

        private sealed record Entry(long Sequence, TestResult Result);

        public Task<TestResult?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            _testResults.TryGetValue(id, out var entry);

            return Task.FromResult(entry?.Result);
        }

        public Task<IReadOnlyList<TestResult>> GetAllAsync(TestStatus? status = null, CancellationToken ct = default)
        {
            var query = _testResults.Values.AsEnumerable();

            if (status.HasValue)
                query = query.Where(e => e.Result.Status == status.Value);

            IReadOnlyList<TestResult> results = query
                .OrderBy(e => e.Sequence)
                .Select(e => e.Result)
                .ToList();

            return Task.FromResult(results);
        }

        public Task<IReadOnlyList<TestResult>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
        {
            // Lookup per id instead of scanning the whole collection.
            IReadOnlyList<TestResult> results = ids
                .Distinct()
                .Select(id => _testResults.TryGetValue(id, out var entry) ? entry : null)
                .Where(entry => entry is not null)
                .OrderBy(entry => entry!.Sequence)
                .Select(entry => entry!.Result)
                .ToList();

            return Task.FromResult(results);
        }

        public Task AddAsync(TestResult result, CancellationToken ct = default)
        {
            var entry = new Entry(Interlocked.Increment(ref _sequence), result);

            if (!_testResults.TryAdd(result.Id, entry))
                throw new InvalidOperationException($"A test result with Id {result.Id} already exists.");

            return Task.CompletedTask;
        }
    }
}