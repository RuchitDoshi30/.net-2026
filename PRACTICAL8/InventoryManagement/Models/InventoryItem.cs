using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Models
{
    public class InventoryItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(100)]
        [Display(Name = "Product name")]
        public string ProductName { get; set; } = string.Empty;

        [Required(ErrorMessage = "SKU is required.")]
        [StringLength(30)]
        [Display(Name = "SKU")]
        public string Sku { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Supplier is required.")]
        [StringLength(80)]
        public string Supplier { get; set; } = string.Empty;

        [Range(0, 100000, ErrorMessage = "Quantity must be 0 or greater.")]
        public int Quantity { get; set; }

        [Range(0, 10000, ErrorMessage = "Reorder level must be 0 or greater.")]
        [Display(Name = "Reorder level")]
        public int ReorderLevel { get; set; } = 10;

        [Range(0.01, 10000000, ErrorMessage = "Unit price must be greater than 0.")]
        [Display(Name = "Unit price")]
        public decimal UnitPrice { get; set; }

        public decimal StockValue => Quantity * UnitPrice;
        public bool IsLowStock => Quantity <= ReorderLevel;
    }
}
