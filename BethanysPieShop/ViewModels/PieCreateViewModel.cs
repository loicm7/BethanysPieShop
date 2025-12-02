using BethanysPieShop.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BethanysPieShop.ViewModels
{
    public class PieCreateViewModel
    {

        // public SelectList SelectListCategory { get; set; }
        //  public Pie? Pie { get; set; }


        /*  public PieCreateViewModel(SelectList selectListCategory, Pie? pie) 
          {
              SelectListCategory = selectListCategory;
              Pie = pie;
          }*/

       
        public IEnumerable<SelectListItem>? Categories { get; set; }

        public Pie Pie { get; set; }


       /* public PieCreateViewModel(string selectedCategory, List<SelectListItem> categoriesSelectList)
        {
            SelectedCategory = selectedCategory;
            CategoriesSelectList = categoriesSelectList;
        }*/
        // List of Category
    }
}
