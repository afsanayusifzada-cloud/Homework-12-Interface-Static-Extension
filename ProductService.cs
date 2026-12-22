using System.Security.Cryptography.X509Certificates;

namespace Homework_12_Interface_Static_Extension
{
    public class ProductService : IProductService
    {
        private List<Product> products = new List<Product>();
        public void AddProduct(Product product)
        {
            products.Add(product);
        }
        public List<Product> GetAllProducts()
        {
            return products;
        }
        public Product GetProductById(int id)
        {
            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].Id == id)
                {
                    return products[i];
                }
            }
            return null;
        }
        public void DeleteProduct(int id)
        {
            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].Id == id)
                {
                    products.RemoveAt(i);
                    return;
                }
            }
        }
    }
    public interface IOrderService
    {
        bool CreateOrder(int productId, int quantity);
        decimal GetTotalPrice(int productId, int quantity);
    }
}


