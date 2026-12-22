using Homework_12_Interface_Static_Extension;
using Homework_12_Interface_Static_Extension.Extensions;
class Program
{
    static void Main(string[] args)
    {
        ICardService service = new CardService();
        DebitCard debit = new DebitCard(1, "1234567812345678", 500);
        CreditCard credit = new CreditCard(2, "1111222233334444", 100, 300);
        service.AddCard(debit);
        service.AddCard(credit);
        service.AddCard(new DebitCard(3, "1234567812345678", 50));
        Card searchCard = service.GetCardByNumber("1234567812345678");
        Console.WriteLine(searchCard);
        Console.WriteLine(debit.MaskCardNumber());
        debit.ExpenseWithBonus(100);
        Console.WriteLine(debit);
        credit.ExpenseWithBonus(250);
        Console.WriteLine(credit);

        IProductService productService = new ProductService();
        IOrderService orderService = new OrderService(productService);
        Product phone = new Product(1, "Telefon", 500, 10);
        Product laptop = new Product(2, "Noutbuk", 1500, 5);
        Product mouse = new Product(3, "Sican", 20, 50);
        productService.AddProduct(phone);
        productService.AddProduct(laptop);
        productService.AddProduct(mouse);


        Console.WriteLine("Butun mehsullar:");
        List<Product> allProducts = productService.GetAllProducts();
        for (int i = 0; i < allProducts.Count; i++)
        {
            Console.WriteLine(allProducts[i].Id + " | " + allProducts[i].Name + " | " + allProducts[i].Price + " | " + allProducts[i].StockCount);
        }
        Product foundProduct = productService.GetProductById(2);
        if (foundProduct == null)
        {
            Console.WriteLine("Mehsul tapilmadi");
        }
        else
        {
            Console.WriteLine("Tapilan mehsul: " + foundProduct.Name);
        }
        Product missingProduct = productService.GetProductById(99);
        if (missingProduct == null)
        {
            Console.WriteLine("99 nomreli mehsul tapilmadi");
        }
        bool firstOrder = orderService.CreateOrder(1, 3);
        Console.WriteLine("Sifaris neticesi: " + firstOrder);
        Console.WriteLine("Telefon stoku: " + phone.StockCount);
        decimal totalPrice = orderService.GetTotalPrice(1, 3);
        Console.WriteLine("Umumi qiymet: " + totalPrice);

        bool secondOrder = orderService.CreateOrder(1, 100);
        Console.WriteLine("100 eded sifaris neticesi: " + secondOrder);

        productService.DeleteProduct(3);
        Console.WriteLine("Silindikden sonra mehsullar:");
        List<Product> remainingProducts = productService.GetAllProducts();
        for (int i = 0; i < remainingProducts.Count; i++)
        {
            Console.WriteLine(remainingProducts[i].Id + " | " + remainingProducts[i].Name + " | " + remainingProducts[i].Price + " | " + remainingProducts[i].StockCount);
        }
    }
}