using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Labb1_LINQ.Models
{
    public class Orders
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Column(TypeName = "Date")]
        public DateTime OrderDate { get; set; } = default!;

        [Required]
        public int TotalAmount { get; set; } = 0;

        [Required]
        public string Status { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Unitprice { get; set; } = 0;

        // Foreign key
        [Required]
        public int CustomerId { get; set; }

        // Navigation property
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; } = default!;

    }
}
