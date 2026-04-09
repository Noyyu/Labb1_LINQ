using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Labb1_LINQ.Models
{
    public class OrderDetail
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int Quantity { get; set; }= 0;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; } = 0;

        [Required]
        public int ProductId {  get; set; }
        [ForeignKey("ProductId")]
        public Products Product { get; set; } = default!;


        [Required]
        public int OrderId {  get; set; }

        [ForeignKey("OrderId")]
        public Orders Order { get; set; } = default!;
    }
}
