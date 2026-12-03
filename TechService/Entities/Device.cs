using System.ComponentModel.DataAnnotations;

namespace TechService.Models;

public class Device
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Brand { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Model { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? SerialNumber { get; set; }

    public int CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    public ICollection<RepairOrder> RepairOrders { get; set; } = new List<RepairOrder>();
}
