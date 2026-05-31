using System.ComponentModel.DataAnnotations;

/// <summary>
/// Server entity. This is the master table.
/// </summary>
public class Server
{
    /// <summary>
    /// Server identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Server name.
    /// </summary>
    [Required(ErrorMessage = "Введите название сервера")]
    [StringLength(100, ErrorMessage = "Название сервера слишком длинное")]
    public string Name { get; set; } = "";

    /// <summary>
    /// Databases stored on this server.
    /// </summary>
    public ICollection<DatabaseInfo> Databases { get; set; } = new List<DatabaseInfo>();
}
