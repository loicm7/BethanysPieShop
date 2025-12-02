namespace BethanysPieShop.Models
{
    public class OrderRepository : IOrderRepository
    {
        private readonly BethanysPieShopDbContext _bethanysPieShopDbContext;
        private readonly IShoppingCart _shoppingCart;
        public OrderRepository(BethanysPieShopDbContext bethanysPieShopDbContext, IShoppingCart shoppingCart) 
        {
            _bethanysPieShopDbContext = bethanysPieShopDbContext;
            _shoppingCart = shoppingCart;
        }

       public void CreateOrder(Order order)
        {
            order.OrderPlaced = DateTime.Now;

            // on recupere les item dans la shopping cart (shoppingCartItem) pour mettre les infos des items dans la commande
            List<ShoppingCartItem>? shoppingCartItems = _shoppingCart.ShoppingCartItems;

            // on recupere le total des items qui sont dans le shopping cart
            order.OrderTotal = _shoppingCart.GetShoppingCartTotal();

            order.OrderDetails = new List<OrderDetail>();

            foreach (var item in shoppingCartItems)
            {
                OrderDetail orderDetail = new OrderDetail
                {
                    Amount = item.Amount,
                    Price = item.Pie.Price,
                    PieId = item.Pie.PieId

                };
                order.OrderDetails.Add(orderDetail);
            }

            _bethanysPieShopDbContext.Orders.Add(order);

            _bethanysPieShopDbContext.SaveChanges();
            // ensuite 
        }

    }
}
