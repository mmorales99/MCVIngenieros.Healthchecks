using System.ComponentModel;

namespace MCVIngenieros.Healthchecks.Abstracts;

// Health check container interface
[EditorBrowsable(EditorBrowsableState.Never)]
public interface IHealthCheckContainer
{
    Task<List<HealthCheckResult>> RunAllChecks(CancellationToken cancellationToken = default);
    Task<HealthCheckResult?> RunCheck(string name, CancellationToken cancellationToken = default);
    Task<List<HealthCheckResult>> RunChecks(IEnumerable<string> names, CancellationToken cancellationToken = default);
    IReadOnlyList<string> GetAllCheckNames();
    void DiscoverHealthChecks();
    IReadOnlyDictionary<string, IHealthCheck> GetAllChecks();
    Task<List<HealthCheckResult>> GetAllChecksResults(CancellationToken cancellationToken = default);
}

