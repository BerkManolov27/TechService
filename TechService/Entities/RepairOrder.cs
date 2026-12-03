using System.ComponentModel.DataAnnotations;

namespace TechService.Models;

public class RepairOrder
{
    public int Id { get; set; }

    public int DeviceId { get; set; }

    [Required]
    [MaxLength(300)]
    public string ReportedProblem { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; }

    public bool IsCompleted { get; set; }

    public Device Device { get; set; } = null!;

    public ICollection<RepairTask> RepairTasks { get; set; } = new List<RepairTask>();
}
