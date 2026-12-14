using BookJourney.Infrastructure.Localization;
using System.ComponentModel.DataAnnotations;

namespace BookJourney.Models
{
    public class Note: IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = BgTexts.Note_BookRequired)]
        [Display(Name = "Книга")]
        public int BookId { get; set; }

        [Display(Name = "Книга")]
        public Book? Book { get; set; }

        [Display(Name = "Дата на създаване")]

        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        [Display(Name = "Страница")]
        [Required(ErrorMessage = BgTexts.Note_PageRequired)]
        public int? Page { get; set; }

        [Required(ErrorMessage = BgTexts.Note_ContentRequired)]
        [StringLength(1000, MinimumLength = 2, ErrorMessage = BgTexts.Note_ContentLength)]
        [Display(Name = "Съдържание на бележката")]
        public string NoteContent { get; set; } = null!;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Page == null) yield break;

            var totalPages = Book?.TotalPages;
            if (totalPages == null || totalPages <= 0) yield break;

            if (Page.Value < 1 || Page.Value > totalPages.Value)
            {
                var pageProp = validationContext.ObjectType.GetProperty(nameof(Page));
                var displayAttr = pageProp?
                    .GetCustomAttributes(typeof(DisplayAttribute), false)
                    .FirstOrDefault() as DisplayAttribute;

                var displayName = displayAttr?.Name ?? "Страница";

                yield return new ValidationResult(
                    string.Format(BgTexts.Note_PageRange, displayName, totalPages.Value),
                    new[] { nameof(Page) });
            }
        }


    }
}
