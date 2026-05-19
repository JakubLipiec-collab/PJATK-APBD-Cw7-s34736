using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cw7.Models;

[Table("PCComponents")]
public class PcComponent
{
    public int PcId { get; set; }
    public Pc Pc { get; set; } = null!;

    [MaxLength(10)]
    public string ComponentCode { get; set; } = string.Empty;
    public Component Component { get; set; } = null!;

    public int Amount { get; set; }
}