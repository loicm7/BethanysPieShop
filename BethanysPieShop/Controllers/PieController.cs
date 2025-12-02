using BethanysPieShop.Models;
using BethanysPieShop.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BethanysPieShop.Controllers
{
    public class PieController : Controller
    {
        private readonly IPieRepository _pieRepository;
        private readonly ICategoryRepository _categoryRepository;

        public PieController(IPieRepository pieRepository, ICategoryRepository categoryRepository)
        {
            _pieRepository = pieRepository;
            _categoryRepository = categoryRepository;
        }
        
       /* public IActionResult List() 
        {
            //ViewBag.CurrentCategory = "Cheese Cake.";
           
            PieListViewModel pieListViewModel = new PieListViewModel(_pieRepository.AllPies, "All pies");
            return View(pieListViewModel);

            //return View(_pieRepository.AllPies);
        }
       */
        public IActionResult List(string category)
        {
            PieListViewModel pieListViewModel;

            IEnumerable<Pie> piesOfCurrentCategory;
            string? currentCategory;


            if (!string.IsNullOrEmpty(category))
            {
                 piesOfCurrentCategory = _pieRepository.AllPies.Where(p => p.Category.CategoryName == category).OrderBy(p => p.Name);

                currentCategory = _categoryRepository.AllCategories.FirstOrDefault(c => c.CategoryName == category)?.CategoryName ;

            }
            else
            {
                piesOfCurrentCategory = _pieRepository.AllPies.OrderBy(p => p.Name);
                currentCategory = "All pies";
                 //pieListViewModel = new PieListViewModel(_pieRepository.AllPies, "All pies");

            }

            
            pieListViewModel = new PieListViewModel(piesOfCurrentCategory, currentCategory);

            return View(pieListViewModel);

            
        }

        public IActionResult Details(int id)
        {
            var pie = _pieRepository.GetPiebyId(id);

            if (pie == null)
                return NotFound();

            return View(pie);
        }

        public IActionResult Search()
        {
            
            return View();
        }

        // CRUD operations
        public IActionResult Create()
        {
            // var selectListCategory = new SelectList(_categoryRepository.AllCategories, "CategoryId", "CategoryName");
        
           /* PieCreateViewModel pieCreateViewModel = new PieCreateViewModel();
            var categories = _categoryRepository.AllCategories;

             foreach (var category in categories)
             {
                 SelectListItem item = new SelectListItem
                 {
                     Text = category.CategoryName,
                     Value = category.CategoryId.ToString()

                 };
                 pieCreateViewModel.Categories.Add(item);

             }*/
             

            var categories = _categoryRepository.AllCategories.Select(
               c => new SelectListItem { Value = c.CategoryId.ToString(), Text = c.CategoryName }).ToList();

            PieCreateViewModel pieCreateViewModel = new PieCreateViewModel
            {
                Categories = categories
            };

            return View(pieCreateViewModel);
        }

        [HttpPost]
        public IActionResult Create(PieCreateViewModel pieCreateViewModel)
        {
            

            /*if (!string.IsNullOrEmpty(pieCreateViewModel.SelectedCategory))
            {
                pieCreateViewModel.Pie.Category.CategoryId = pieCreateViewModel.SelectedCategory;
            }*/
            

            if (ModelState.IsValid)
            {
                _pieRepository.AddPie(pieCreateViewModel.Pie);
                return RedirectToAction("PieAddedComplete");
            }
           // ViewBag.Categories = new SelectList(_categoryRepository.AllCategories, "CategoryId", "CategoryName");

            // reload Categories in case of an error
            pieCreateViewModel.Categories = _categoryRepository.AllCategories.Select(
               c => new SelectListItem { Value = c.CategoryId.ToString(), Text = c.CategoryName }).ToList();

            return View(pieCreateViewModel);
        }

        public IActionResult PieAddedComplete()
        {
            ViewBag.PieAdded = "your pie has been added successfully";
            return View();
        }

        public IActionResult Update(int id)
        {
            return View();
        }

        public IActionResult Delete(int id)
        {
            return View();
        }
    }
}
