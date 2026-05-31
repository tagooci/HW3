/// <summary>
/// Report page data.
/// </summary>
public class ReportViewModel
{
    /// <summary>
    /// Full database list.
    /// </summary>
    public List<DatabaseReportRow> Databases { get; set; } = new();

    /// <summary>
    /// Database counts grouped by server.
    /// </summary>
    public List<CountReportRow> Counts { get; set; } = new();

    /// <summary>
    /// Average database size grouped by server.
    /// </summary>
    public List<AverageReportRow> Averages { get; set; } = new();
}

/// <summary>
/// Full database report row.
/// </summary>
public class DatabaseReportRow
{
    /// <summary>
    /// Database name.
    /// </summary>
    public string DatabaseName { get; set; } = "";

    /// <summary>
    /// Server name.
    /// </summary>
    public string ServerName { get; set; } = "";

    /// <summary>
    /// Data size in gigabytes.
    /// </summary>
    public double SizeGb { get; set; }
}

/// <summary>
/// Database count report row.
/// </summary>
public class CountReportRow
{
    /// <summary>
    /// Server name.
    /// </summary>
    public string ServerName { get; set; } = "";

    /// <summary>
    /// Database count.
    /// </summary>
    public int Count { get; set; }
}

/// <summary>
/// Average database size report row.
/// </summary>
public class AverageReportRow
{
    /// <summary>
    /// Server name.
    /// </summary>
    public string ServerName { get; set; } = "";

    /// <summary>
    /// Average database size in gigabytes.
    /// </summary>
    public double AverageSizeGb { get; set; }
}
