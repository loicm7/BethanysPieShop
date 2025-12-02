using Microsoft.EntityFrameworkCore;

namespace BethanysPieShop.Models
{
    public class ShoppingCart : IShoppingCart
    {

        private readonly BethanysPieShopDbContext _bethanysPieShopDbContext;
        public string? ShoppingCartId { get; set; }
        public List<ShoppingCartItem> ShoppingCartItems { get; set; } = default!;
        private ShoppingCart(BethanysPieShopDbContext bethanysPieShopDbContext) 
        {
            _bethanysPieShopDbContext = bethanysPieShopDbContext;
        }
        public static ShoppingCart GetCart(IServiceProvider services)
        {
            ISession? session = services.GetRequiredService<IHttpContextAccessor>()?.HttpContext?.Session;

            BethanysPieShopDbContext context = services.GetService<BethanysPieShopDbContext>() ?? throw new Exception("Error initializing");

            string cartId = session?.GetString("CartId") ?? Guid.NewGuid().ToString();

            session?.SetString("CartId", cartId);

            return new ShoppingCart(context) { ShoppingCartId = cartId };
        }

        public void AddToCart(Pie pie)
        {
            // return null if there is no record found, else, increase the property amount of shoppingCartItem object
           var shoppingCartItem = _bethanysPieShopDbContext.ShoppingCartItems.SingleOrDefault(s => s.Pie.PieId == pie.PieId && s.ShoppingCartId == ShoppingCartId);
           // var shoppingCartItem = _bethanysPieShopDbContext.ShoppingCartItems.Any(s => s.Pie.PieId == pie.PieId && s.ShoppingCartId == ShoppingCartId);
            if (shoppingCartItem == null)
            {
                shoppingCartItem = new ShoppingCartItem
                {
                    Pie = pie,
                    Amount = 1,
                    ShoppingCartId = ShoppingCartId
                };
                _bethanysPieShopDbContext.Add(shoppingCartItem);
            }
            else 
            {
                shoppingCartItem.Amount++;
            }
            _bethanysPieShopDbContext.SaveChanges();
        }
        
        public int RemoveFromCart(Pie pie)
        {
            // on verifie si il existe un  pie (Tarte) dans la shoppingCartItem
            var shoppingCartItem = _bethanysPieShopDbContext.ShoppingCartItems.SingleOrDefault(s => s.Pie.PieId == pie.PieId && s.ShoppingCartId == ShoppingCartId);
            int localAmount = 0;

            if (shoppingCartItem != null)
            {

                if (shoppingCartItem.Amount > 1)
                {
                    shoppingCartItem.Amount--;
                    localAmount = shoppingCartItem.Amount;
                }
                else
                {
                    _bethanysPieShopDbContext.ShoppingCartItems.Remove(shoppingCartItem);
                }

                
            }
            _bethanysPieShopDbContext.SaveChanges();
            return localAmount;
        }

        public List<ShoppingCartItem> GetShoppingCartItems()
        {
            return ShoppingCartItems ??= _bethanysPieShopDbContext.ShoppingCartItems.Where(c => c.ShoppingCartId == ShoppingCartId).Include(s => s.Pie).ToList();
        }
        public void ClearCart()
        {
            var cartItems = _bethanysPieShopDbContext.ShoppingCartItems.Where(s => s.ShoppingCartId == ShoppingCartId);
            _bethanysPieShopDbContext.RemoveRange(cartItems);
            _bethanysPieShopDbContext.SaveChanges();
        }
        public decimal GetShoppingCartTotal()
        {
            var total = _bethanysPieShopDbContext.ShoppingCartItems.
                Where(s => s.ShoppingCartId == ShoppingCartId).Select(s => s.Pie.Price * s.Amount).Sum();
            return total;
        }
       
    }
}
