using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechService.Models;

public class RepairTask
{
    public int Id { get; set; }

    public int RepairOrderId { get; set; }

    [Required]
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    public RepairOrder RepairOrder { get; set; } = null!;
}
