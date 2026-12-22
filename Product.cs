namespace Homework_12_Interface_Static_Extension
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int StockCount { get; set; }
        public Product(int id, string name, decimal price, int stockCount)
        {
            Id = id;
            Name = name;
            Price = price;
            StockCount = stockCount;
        }
    }
    public interface IProductService
    {
        void AddProduct(Product product);
        List<Product> GetAllProducts();
        Product GetProductById(int id);
        void DeleteProduct(int id);
    }
}


