namespace MCVIngenieros.Healthchecks.Options;

public class HealthCheckOptions
{
    public string? CacheDuration { get; set; }
    public string? Timeout { get; set; }
    public string[]? AssembliesToScan { get; set; }
}
