using System.ComponentModel.DataAnnotations;

namespace BlogWeb.Models
{
    public class CategoryMv
    {
        [Key]
        public int CategoryId { get; set; }
        [Required(ErrorMessage ="The Category Name Is Required")]
        [MaxLength(100, ErrorMessage ="The Category Name Cannot Exceed 100 Characters")]
        public string Name { get; set; }
        public string? Description { get; set; }

        public ICollection<PostMv> Posts { get; set; }
    }
}
