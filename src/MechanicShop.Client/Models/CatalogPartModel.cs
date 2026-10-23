using System.ComponentModel.DataAnnotations;

namespace MechanicShop.Client.Models;

public class CatalogPartModel
{
    public Guid PartId { get; set; }

    [Required(ErrorMessage = "Part name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Part name must be between 2 and 100 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Unit cost is required")]
    [Range(0.01, 10000, ErrorMessage = "Cost must be between 0.01 and 10,000")]
    public decimal Cost { get; set; }

    [Required(ErrorMessage = "Stock quantity is required")]
    [Range(0, 1000, ErrorMessage = "Stock quantity cannot exceed 1000")]
    public int StockQuantity { get; set; }

    [Required(ErrorMessage = "Reorder threshold is required")]
    [Range(0, 1000, ErrorMessage = "Reorder threshold must be between 0 and 1000")]
    public int ReorderThreshold { get; set; }
}
