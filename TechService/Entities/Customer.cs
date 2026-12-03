using System.ComponentModel.DataAnnotations;

namespace TechService.Models;

public class Customer
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Phone { get; set; }

    public ICollection<Device> Devices { get; set; } = new List<Device>();
}
