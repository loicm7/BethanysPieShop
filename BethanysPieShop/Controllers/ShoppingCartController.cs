using BethanysPieShop.Models;
using BethanysPieShop.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BethanysPieShop.Controllers
{
   
    public class ShoppingCartController : Controller
    {
        private readonly IPieRepository _pieRepository;
        private readonly IShoppingCart _shoppingCart;

        public ShoppingCartController(IPieRepository pieRepository, IShoppingCart shoppingCart)
        {
            _pieRepository = pieRepository;
            _shoppingCart = shoppingCart;

        }

        // Action method
        public ViewResult Index()
        {
            var items = _shoppingCart.GetShoppingCartItems();
            _shoppingCart.ShoppingCartItems = items;

            var ShoppingCartViewModel = new ShoppingCartViewModel(_shoppingCart,
                _shoppingCart.GetShoppingCartTotal());
            return View(ShoppingCartViewModel);
        }

        public RedirectToActionResult AddToShoppingCart(int pieId)
        {
            // var selectedPied = _pieRepository.GetPiebyId(pieId);
            var selectedPied = _pieRepository.AllPies.FirstOrDefault(p => p.PieId == pieId);

            if(selectedPied != null)
            {
                _shoppingCart.AddToCart(selectedPied);
            }
            return RedirectToAction("Index");
        }

        public RedirectToActionResult RemoveFromShoppingCart(int pieId)
        {
            // var selectedPied = _pieRepository.GetPiebyId(pieId);
            var selectedPied = _pieRepository.AllPies.FirstOrDefault(p => p.PieId == pieId);

            if (selectedPied != null)
            {
                _shoppingCart.RemoveFromCart(selectedPied);
            }
            return RedirectToAction("Index");
        }
    }
}
