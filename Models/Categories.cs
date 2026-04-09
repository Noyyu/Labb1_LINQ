using System.ComponentModel.DataAnnotations;
namespace Labb1_LINQ.Models
{
    public class Categories
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

    }
}