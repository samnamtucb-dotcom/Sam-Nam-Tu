namespace Sam_Nam_Tu.Models.Data
{
    public class SeedData
    {
        //Gia lap csdl danh muc san pham Category
        public static List<Category> Categories = new List<Category>()
{
    new Category{CategoryId=1, CategoryName="Electronics" },
    new Category{CategoryId=2, CategoryName="Food" },
    new Category{CategoryId=3, CategoryName="Clothing" },
    new Category{CategoryId=4, CategoryName="Armor" }
};
        //Gia lap csdl san pham Product
        public static List<Product> Products = new List<Product>()
 {
     new Product{ProductId=1, ProductName="Laptop", Price=999.99m, CategoryId=1 },
     new Product{ProductId=2, ProductName="Iphone 69 Pro Max", Price=499.99m, CategoryId=1 },
     new Product{ProductId=3, ProductName="Khô gà vị bò", Price=19.99m, CategoryId=2 },
     new Product{ProductId=4, ProductName="Khô bò vị gà", Price=9.99m, CategoryId=2 },
     new Product{ProductId=5, ProductName="Áo chống đạn", Price=99.99m, CategoryId=4 }
 };

    }
}
