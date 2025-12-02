using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BethanysPieShop.Models
{
    public class Pie
    {
        [BindNever]
        public int PieId { get; set; }

        [Required(ErrorMessage = "Please enter the name of the pie")]
        [Display(Name = "Pie name")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Short Description")]
        [StringLength(100)]
        public string? ShortDescription { get; set; }

        [Display(Name = "Long Description")]
        [StringLength(500)]
        public string? LongDescription { get; set; }

        [Display(Name = "Allergy Information")]
        [StringLength(50)]
        public string? AllergyInformation { get; set; }

        [Required(ErrorMessage = "Please enter the price")]
        [Display(Name = "Price")]
        //  [RegularExpression(@"^\d+(\.\d{1,2})?$")]
        [Range(1, 999.99)]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Price { get; set; }

        [Display(Name = "Image Url")]
        [StringLength(150)]
        public string? ImageUrl { get; set; }

        [Display(Name = "Image Thumbnail Url")]
        [StringLength(150)]
        public string? ImageThumbnailUrl { get; set; }

        [Required(ErrorMessage = "Please select yes or no")]
        [Display(Name = "Pie Of The Week")]
        public bool IsPieOfTheWeek { get; set; }

        [Required(ErrorMessage = "Please select yes or no")]
        [Display(Name = "In Stock")]
        public bool InStock { get; set; }

        [Required(ErrorMessage = "Please select a category")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        public Category? Category { get; set; } = default!;

    }
}
