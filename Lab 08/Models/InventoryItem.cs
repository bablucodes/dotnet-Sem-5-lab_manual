using System.ComponentModel.DataAnnotations;

namespace practical_08.Models;

public class InventoryItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter the product name.")]
    [StringLength(100)]
    [Display(Name = "Product name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a category.")]
    [StringLength(60)]
    public string Category { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "9999999.99", ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative.")]
    [Display(Name = "Quantity in stock")]
    public int Quantity { get; set; }
}
