using System.ComponentModel.DataAnnotations;
namespace Sam_Nam_Tu.Models

{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public List<Product>? Products { get; set; } //Navigation property
    }

}