using System.ComponentModel.DataAnnotations;

namespace Shop.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa jest wymagana.")]
        [StringLength(100, ErrorMessage = "Nazwa może mieć maksymalnie 100 znaków.")]
        [Display(Name = "Nazwa")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Towary")]
        public ICollection<Article> Articles { get; set; } = new List<Article>();
    }
}
