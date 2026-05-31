using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Handles CRUD operations for databases.
/// </summary>
public class DatabaseInfosController : Controller
{
    private readonly AppDbContext context;

    /// <summary>
    /// Creates the controller.
    /// </summary>
    /// <param name="context">Application database context.</param>
    public DatabaseInfosController(AppDbContext context)
    {
        this.context = context;
    }

    /// <summary>
    /// Shows all databases with their server names.
    /// </summary>
    /// <returns>Database list view.</returns>
    public IActionResult Index()
    {
        List<DatabaseInfo> databases = context.Databases
            .Include(database => database.Server)
            .OrderBy(database => database.Name)
            .ToList();

        return View(databases);
    }

    /// <summary>
    /// Shows database creation form.
    /// </summary>
    /// <returns>Creation form view.</returns>
    public IActionResult Create()
    {
        FillServersSelectList();
        return View(new DatabaseInfo());
    }

    /// <summary>
    /// Creates a database.
    /// </summary>
    /// <param name="database">Database form data.</param>
    /// <returns>Redirect to list or form with validation errors.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(DatabaseInfo database)
    {
        ValidateSize(database);

        if (!ModelState.IsValid)
        {
            FillServersSelectList(database.ServerId);
            return View(database);
        }

        context.Databases.Add(database);
        context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Shows database edit form.
    /// </summary>
    /// <param name="id">Database identifier.</param>
    /// <returns>Edit form or not found result.</returns>
    public IActionResult Edit(int id)
    {
        DatabaseInfo? database = context.Databases.Find(id);

        if (database == null)
        {
            return NotFound();
        }

        FillServersSelectList(database.ServerId);
        return View(database);
    }

    /// <summary>
    /// Updates a database.
    /// </summary>
    /// <param name="id">Database identifier.</param>
    /// <param name="database">Database form data.</param>
    /// <returns>Redirect to list or form with validation errors.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, DatabaseInfo database)
    {
        if (id != database.Id)
        {
            return NotFound();
        }

        ValidateSize(database);

        if (!ModelState.IsValid)
        {
            FillServersSelectList(database.ServerId);
            return View(database);
        }

        context.Databases.Update(database);
        context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Shows database delete confirmation.
    /// </summary>
    /// <param name="id">Database identifier.</param>
    /// <returns>Delete confirmation view or not found result.</returns>
    public IActionResult Delete(int id)
    {
        DatabaseInfo? database = context.Databases
            .Include(item => item.Server)
            .FirstOrDefault(item => item.Id == id);

        if (database == null)
        {
            return NotFound();
        }

        return View(database);
    }

    /// <summary>
    /// Deletes a database.
    /// </summary>
    /// <param name="id">Database identifier.</param>
    /// <returns>Redirect to database list.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        DatabaseInfo? database = context.Databases.Find(id);

        if (database == null)
        {
            return NotFound();
        }

        context.Databases.Remove(database);
        context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    private void FillServersSelectList(int? selectedId = null)
    {
        ViewBag.ServerId = new SelectList(
            context.Servers.OrderBy(server => server.Name).ToList(),
            nameof(Server.Id),
            nameof(Server.Name),
            selectedId);
    }

    private void ValidateSize(DatabaseInfo database)
    {
        if (database.SizeGb < 0)
        {
            ModelState.AddModelError(nameof(DatabaseInfo.SizeGb), "Объем данных не может быть отрицательным.");
        }
    }
}
