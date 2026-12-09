using System.ComponentModel.DataAnnotations;

namespace Shop.Models.ViewModels
{
    public class ArticleModel
    {
        public enum Category
        {
            Sweet,
            Snacks,
            Fish,
            Meat,
            Fruits,
            Vegetables
        }

        public ArticleModel()
        {
        }

        public ArticleModel(string name, int price, DateTime? expireDate, Category articleCategory)
        {
            Name = name;
            Price = price;
            ExpireDate = expireDate;
            ArticleCategory = articleCategory;
        }

        [Required(ErrorMessage = "Nazwa jest wymagana.")]
        [StringLength(200, ErrorMessage = "Nazwa może mieć maksymalnie 200 znaków.")]
        [Display(Name = "Nazwa")]
        public string Name { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Cena nie może być ujemna.")]
        [Display(Name = "Cena (gr)")]
        public int Price { get; set; }

        [Display(Name = "Data ważności")]
        [DataType(DataType.Date)]
        public DateTime? ExpireDate { get; set; }

        [Display(Name = "Kategoria")]
        public Category ArticleCategory { get; set; }
    }
}
