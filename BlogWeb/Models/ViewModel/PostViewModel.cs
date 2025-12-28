using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BlogWeb.Models.ViewModel
{
    public class PostViewModel
    {
        public PostMv Post { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem> Category { get; set; }
        public IFormFile FeatureImage { get; set; }
    }
}
