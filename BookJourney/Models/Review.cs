using System.ComponentModel.DataAnnotations;
using BookJourney.Infrastructure.Localization;
namespace BookJourney.Models
{
    public class Review
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!;
        public ApplicationUser? User { get; set; }

        [Required(ErrorMessage = BgTexts.Review_BookRequired)]
        [Display(Name = "Книга")]
        public int BookId { get; set; }

        [Display(Name = "Книга")]
        public Book? Book { get; set; }

        [Required(ErrorMessage = BgTexts.Review_TextRequired)]
        [StringLength(1000, MinimumLength = 2, ErrorMessage = BgTexts.Review_TextLength)]
        [Display(Name = "Рецензия")]
        public string Text { get; set; } = null!;

        [Required(ErrorMessage = BgTexts.Review_NoRating)]      
        [Display(Name = "Оценка")]
        public int? Rating { get; set; }

        [Display(Name = "Дата на публикуване")]
        public DateTime PublishedOn { get; set; } = DateTime.UtcNow;
    }
}
