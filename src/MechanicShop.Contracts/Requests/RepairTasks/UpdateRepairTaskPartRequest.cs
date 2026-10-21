using System.ComponentModel.DataAnnotations;

namespace MechanicShop.Contracts.Requests.RepairTasks;

public class UpdateRepairTaskPartRequest
{
    [Required(ErrorMessage = "Part ID is required.")]
    public Guid PartId { get; set; }

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100.")]
    public int QuantityRequired { get; set; }
}