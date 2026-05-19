using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cw7.Models;

[Table("Components")]
public class Component
{
    [Key]
    [MaxLength(10)]
    public string Code { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int ComponentManufacturersId { get; set; }
    public ComponentManufacturer ComponentManufacturer { get; set; } = null!;

    public int ComponentTypesId { get; set; }
    public ComponentType ComponentType { get; set; } = null!;

    public IEnumerable<PcComponent> PcComponents { get; set; } = [];
}