using System.ComponentModel.DataAnnotations;

namespace EmployeeManagerApp.Models;

public class Equipment
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Item name is required.")]
    [StringLength(100)]
    [Display(Name = "Item Name")]
    public string ItemName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required.")]
    [StringLength(100)]
    public string Category { get; set; } = string.Empty;

    [Range(typeof(decimal), "1", "500000", ErrorMessage = "Price must be between 1 and 500,000.")]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }
}
