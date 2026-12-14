using System.ComponentModel.DataAnnotations;

namespace BookJourney.Enums
{
    public enum ReadingStatus
    {
        [Display(Name = "Набелязана за четене")]
        Planned,

        [Display(Name = "Чете се")]
        Reading,

        [Display(Name = "Прочетена")]
        Finished
    }
}
