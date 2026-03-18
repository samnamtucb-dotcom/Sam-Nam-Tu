using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Sam_Nam_Tu.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        [Required(ErrorMessage = "Phải nhập tên sản phẩm")]
        public string? ProductName { get; set; }
        [Range (0.1,10000,ErrorMessage = "Giá sản phẩm phải lớn hơn 0 ")]
        public decimal ProductPrice { get; set; }

        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal Price { get; set; }
    }
}