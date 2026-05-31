/// <summary>
/// Creates initial data for the application database.
/// </summary>
public static class DbInitializer
{
    /// <summary>
    /// Adds seed data if the database is empty.
    /// </summary>
    /// <param name="context">Application database context.</param>
    public static void Seed(AppDbContext context)
    {
        if (context.Servers.Any())
        {
            return;
        }

        Server[] servers =
        {
            new() { Name = "Main-SQL-01" },
            new() { Name = "Reserve-SQL-02" },
            new() { Name = "Analytics-DB-03" },
            new() { Name = "Archive-DB-04" }
        };

        context.Servers.AddRange(servers);
        context.SaveChanges();

        context.Databases.AddRange(
            new DatabaseInfo { Name = "clients", ServerId = servers[0].Id, SizeGb = 120 },
            new DatabaseInfo { Name = "orders", ServerId = servers[0].Id, SizeGb = 340 },
            new DatabaseInfo { Name = "payments", ServerId = servers[0].Id, SizeGb = 220 },
            new DatabaseInfo { Name = "logs_today", ServerId = servers[1].Id, SizeGb = 80 },
            new DatabaseInfo { Name = "logs_month", ServerId = servers[1].Id, SizeGb = 650 },
            new DatabaseInfo { Name = "backup_clients", ServerId = servers[1].Id, SizeGb = 125 },
            new DatabaseInfo { Name = "sales_mart", ServerId = servers[2].Id, SizeGb = 410 },
            new DatabaseInfo { Name = "marketing_mart", ServerId = servers[2].Id, SizeGb = 260 },
            new DatabaseInfo { Name = "events", ServerId = servers[2].Id, SizeGb = 900 },
            new DatabaseInfo { Name = "old_orders", ServerId = servers[3].Id, SizeGb = 700 },
            new DatabaseInfo { Name = "old_logs", ServerId = servers[3].Id, SizeGb = 1100 },
            new DatabaseInfo { Name = "documents", ServerId = servers[3].Id, SizeGb = 310 });

        context.SaveChanges();
    }
}
