using BethanysPieShop.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BethanysPieShop.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdministrationController: Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IPieRepository _pieRepository;
        public AdministrationController(UserManager<IdentityUser> userManager, IPieRepository pieRepository)
        {
            _userManager = userManager;
            _pieRepository = pieRepository;
        }

        public IActionResult ListUsers()
        {
            IEnumerable<IdentityUser> allUsers;
             allUsers = _userManager.Users;

            if (allUsers == null)
            {
                return View();
            }
            return View(allUsers);
        }

        public IActionResult UserDetails(int id)
        {
           
            var user = _userManager.Users.Where(u => u.Id == id.ToString());

            if (user != null)
            {
                return View(user);
            }
            return NotFound();
        }
        
        public IActionResult PieManager()
        {
            var pies = _pieRepository.AllPies;
            return View(pies);
        }
    }
}
