using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; 

namespace Labb1_LINQ.Models
{
    public class Products
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        public int StockQuantity { get; set; } = 0;

        // Foreign key
        public int CategoryId { get; set; }
        public int SupplierId { get; set; }

        // Navigation property
        [ForeignKey("CategoryId")]
        public Categories Category { get; set; } = default!;

        [ForeignKey("SupplierId")]
        public Supplier Supplier { get; set; } = default!;

    }
}
