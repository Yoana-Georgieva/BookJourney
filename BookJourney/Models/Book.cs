using BookJourney.Enums;
using BookJourney.Infrastructure.Localization;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookJourney.Models
{
    public class Book
    {
        [Required]
        public string? UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public int Id { get; set; }

        [Required(ErrorMessage = BgTexts.Book_TitleRequired)]
        [MaxLength(100, ErrorMessage = BgTexts.Book_TitleMaxLength)]
        [Display(Name = "Заглавие")]
        public string Title { get; set; }

        [Required(ErrorMessage = BgTexts.Book_AuthorRequired)]
        [MaxLength(100, ErrorMessage = BgTexts.Book_AuthorMaxLength)]
        [Display(Name = "Автор")]
        public string Author { get; set; }
        public string? CoverImagePath { get; set; }

        [NotMapped]
        [Display(Name = "Снимка на корицата")]
        public IFormFile? CoverFile { get; set; }

        [Required(ErrorMessage = BgTexts.Book_GenreRequired)]
        [Display(Name = "Жанр")]
        public Genre Genre { get; set; }

        [Required(ErrorMessage = BgTexts.Book_TotalPagesRequired)]
        [Range(1, int.MaxValue, ErrorMessage = BgTexts.Book_TotalPagesRange)]
        [Display(Name = "Общ брой страници")]
        public int TotalPages { get; set; }

        [Required(ErrorMessage = BgTexts.UserBook_StatusRequired)]
        [Display(Name = "Статус")]
        public ReadingStatus Status { get; set; }

        [Display(Name = "Прочетени страници")]
        [Required(ErrorMessage = BgTexts.PagesRead_Required)]
        public int PagesRead { get; set; }

        [Display(Name = "Дата на добавяне")]
        public DateTime DateAdded { get; set; } = DateTime.UtcNow;

        public ICollection<Review>? Reviews { get; set; }

    }
}
