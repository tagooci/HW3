using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Builds report pages.
/// </summary>
public class ReportsController : Controller
{
    private readonly AppDbContext context;

    /// <summary>
    /// Creates the controller.
    /// </summary>
    /// <param name="context">Application database context.</param>
    public ReportsController(AppDbContext context)
    {
        this.context = context;
    }

    /// <summary>
    /// Shows the report with three sections.
    /// </summary>
    /// <returns>Report view.</returns>
    public IActionResult Index()
    {
        ReportViewModel model = new()
        {
            Databases = context.Databases
                .Include(database => database.Server)
                .OrderBy(database => database.Name)
                .Select(database => new DatabaseReportRow
                {
                    DatabaseName = database.Name,
                    ServerName = database.Server!.Name,
                    SizeGb = database.SizeGb
                })
                .ToList(),

            Counts = context.Databases
                .GroupBy(database => database.Server!.Name)
                .Select(group => new CountReportRow
                {
                    ServerName = group.Key,
                    Count = group.Count()
                })
                .OrderBy(row => row.ServerName)
                .ToList(),

            Averages = context.Databases
                .GroupBy(database => database.Server!.Name)
                .Select(group => new AverageReportRow
                {
                    ServerName = group.Key,
                    AverageSizeGb = group.Average(database => database.SizeGb)
                })
                .OrderByDescending(row => row.AverageSizeGb)
                .ToList()
        };

        return View(model);
    }
}
