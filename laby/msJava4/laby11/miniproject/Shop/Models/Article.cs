using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop.Models
{
    public class Article
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa jest wymagana.")]
        [StringLength(200, ErrorMessage = "Nazwa może mieć maksymalnie 200 znaków.")]
        [Display(Name = "Nazwa")]
        public string Name { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "1000000", ErrorMessage = "Cena nie może być ujemna.")]
        [Display(Name = "Cena (zł)")]
        [DisplayFormat(DataFormatString = "{0:0.00} zł", ApplyFormatInEditMode = false)]
        public decimal Price { get; set; }

        [Display(Name = "Data ważności")]
        [DataType(DataType.Date)]
        public DateTime? ExpireDate { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Kategoria jest wymagana.")]
        [Display(Name = "Kategoria")]
        public int CategoryId { get; set; }

        [Display(Name = "Kategoria")]
        public Category? Category { get; set; }

        [Display(Name = "Ścieżka do zdjęcia")]
        [StringLength(255, ErrorMessage = "Ścieżka może mieć maksymalnie 255 znaków.")]
        public string? FilePath { get; set; }

        [NotMapped]
        public string ImagePath =>
            string.IsNullOrWhiteSpace(FilePath) ? "/pictures/default.jpg" : FilePath;
    }
}
