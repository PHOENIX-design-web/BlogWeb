using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlogWeb.Models
{
    public class CommentMv
    {

        [Key]
        public int CommentId { get; set; }
        [Required(ErrorMessage = "The UserName Is Required")]
        [MaxLength(200, ErrorMessage = "The UserName Cannot Exceed 200 Characters")]
        public string UserName { get; set; }
        [DataType(DataType.Date)]
        public DateTime CommentDate { get; set; }
        [Required]
        public string Content { get; set; }
        [ForeignKey("Post")]
        public int PostId { get; set; }
        public PostMv Post { get; set; }



    }
}
