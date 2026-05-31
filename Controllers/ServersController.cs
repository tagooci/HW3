using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Handles CRUD operations for servers.
/// </summary>
public class ServersController : Controller
{
    private readonly AppDbContext context;

    /// <summary>
    /// Creates the controller.
    /// </summary>
    /// <param name="context">Application database context.</param>
    public ServersController(AppDbContext context)
    {
        this.context = context;
    }

    /// <summary>
    /// Shows all servers.
    /// </summary>
    /// <returns>Servers list view.</returns>
    public IActionResult Index()
    {
        List<Server> servers = context.Servers.OrderBy(server => server.Name).ToList();
        return View(servers);
    }

    /// <summary>
    /// Shows server creation form.
    /// </summary>
    /// <returns>Creation form view.</returns>
    public IActionResult Create()
    {
        return View(new Server());
    }

    /// <summary>
    /// Creates a server.
    /// </summary>
    /// <param name="server">Server form data.</param>
    /// <returns>Redirect to list or form with validation errors.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Server server)
    {
        if (!ModelState.IsValid)
        {
            return View(server);
        }

        context.Servers.Add(server);
        context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Shows server edit form.
    /// </summary>
    /// <param name="id">Server identifier.</param>
    /// <returns>Edit form or not found result.</returns>
    public IActionResult Edit(int id)
    {
        Server? server = context.Servers.Find(id);

        if (server == null)
        {
            return NotFound();
        }

        return View(server);
    }

    /// <summary>
    /// Updates a server.
    /// </summary>
    /// <param name="id">Server identifier.</param>
    /// <param name="server">Server form data.</param>
    /// <returns>Redirect to list or form with validation errors.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Server server)
    {
        if (id != server.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(server);
        }

        context.Servers.Update(server);
        context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Shows server delete confirmation.
    /// </summary>
    /// <param name="id">Server identifier.</param>
    /// <returns>Delete confirmation view or not found result.</returns>
    public IActionResult Delete(int id)
    {
        Server? server = context.Servers
            .Include(item => item.Databases)
            .FirstOrDefault(item => item.Id == id);

        if (server == null)
        {
            return NotFound();
        }

        ViewBag.CanDelete = !server.Databases.Any();
        return View(server);
    }

    /// <summary>
    /// Deletes a server if it has no related databases.
    /// </summary>
    /// <param name="id">Server identifier.</param>
    /// <returns>Redirect to list or delete page with warning.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        Server? server = context.Servers
            .Include(item => item.Databases)
            .FirstOrDefault(item => item.Id == id);

        if (server == null)
        {
            return NotFound();
        }

        if (server.Databases.Any())
        {
            ModelState.AddModelError("", "Удаление запрещено: на сервере есть связанные базы данных.");
            ViewBag.CanDelete = false;
            return View(server);
        }

        context.Servers.Remove(server);
        context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
}
