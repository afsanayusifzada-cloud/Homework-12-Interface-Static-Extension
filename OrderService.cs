namespace Homework_12_Interface_Static_Extension
{
    internal class OrderService : IOrderService
    {
        private IProductService _productService;
        public OrderService(IProductService productService)
        {
            this._productService = productService;
        }
        public bool CreateOrder(int productId, int quantity)
        {
            Product product = _productService.GetProductById(productId);
            if (product == null)
            {
                return false;
            }
            if (quantity > product.StockCount)
            {
                return false;
            }
            product.StockCount -= quantity;
            return true;
        }
        public decimal GetTotalPrice(int productId, int quantity)
        {
            Product product = _productService.GetProductById(productId);
            if (product == null)

            {
                return 0;
            }
            return product.Price * quantity;
        }
    }
}

