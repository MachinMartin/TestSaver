using TestSaver.API.Entities;

namespace TestSaver.API.Repositories
{
    public interface ITestResultRepository
    {
        Task<TestResult?> GetByIdAsync(Guid id, CancellationToken ct = default);

        // status == null means "no filter"
        Task<IReadOnlyList<TestResult>> GetAllAsync(TestStatus? status = null, CancellationToken ct = default);

        Task<IReadOnlyList<TestResult>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default);

        Task AddAsync(TestResult result, CancellationToken ct = default);
    }
}