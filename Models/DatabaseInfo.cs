using System.ComponentModel.DataAnnotations;

/// <summary>
/// Database entity. This is the detail table.
/// </summary>
public class DatabaseInfo
{
    /// <summary>
    /// Database identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Related server identifier.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Выберите сервер")]
    public int ServerId { get; set; }

    /// <summary>
    /// Related server.
    /// </summary>
    public Server? Server { get; set; }

    /// <summary>
    /// Database name.
    /// </summary>
    [Required(ErrorMessage = "Введите название БД")]
    [StringLength(100, ErrorMessage = "Название БД слишком длинное")]
    public string Name { get; set; } = "";

    /// <summary>
    /// Data size in gigabytes.
    /// </summary>
    [Range(0, double.MaxValue, ErrorMessage = "Объем данных не может быть отрицательным")]
    public double SizeGb { get; set; }
}
