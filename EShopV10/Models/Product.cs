using System.ComponentModel.DataAnnotations;

namespace EShopV10.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public int CategoryId { get; set; }
    }
}
