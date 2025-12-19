using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanArch.FoodApi.Models
{
    [Table("product", Schema = "public")]
    public class Product
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string? Name { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("price")]
        public double Price { get; set; }

        [Column("original_price")]
        public double? OriginalPrice { get; set; }

        [Column("image")]
        public string? Image { get; set; }

        [Column("category_id")]
        public int? CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        [Column("brand")]
        public string? Brand { get; set; }

        [Column("rating")]
        public double? Rating { get; set; }

        [Column("stock")]
        public int Stock { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}