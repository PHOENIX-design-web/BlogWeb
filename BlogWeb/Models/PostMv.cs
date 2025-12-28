using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlogWeb.Models
{
    public class PostMv
    {
        [Key]
        public int PostId { get; set; }
        [Required(ErrorMessage ="Title is required")]
        [MaxLength(200, ErrorMessage ="Title cannot exceed 200 characters")]
        public string Title { get; set; }
        [Required(ErrorMessage = "Content is required")]

        public String Content { get; set; }
        [Required(ErrorMessage = "Author is required")]
        [MaxLength(100, ErrorMessage = "Title cannot exceed 100 characters")]

        public String Author { get; set; }
        [ValidateNever]
        public String FeatureImagePath { get; set; }
        [DataType(DataType.Date)]
        public DateTime PublishedDate { get; set; }=DateTime.Now;
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        [ValidateNever]
        public CategoryMv Category {  get; set; }
        [ValidateNever]
        public ICollection<CommentMv> Comments { get; set; }
    }
}
