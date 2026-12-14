using System.ComponentModel.DataAnnotations;

namespace BookJourney.Enums
{
    public enum Genre
    {
        [Display(Name = "Роман")]
        Novel,

        [Display(Name = "Повест")]
        Novella,

        [Display(Name = "Разкази")]
        ShortStories,

        [Display(Name = "Поезия")]
        Poetry,

        [Display(Name = "Фентъзи")]
        Fantasy,

        [Display(Name = "Научна фантастика")]
        SciFi,

        [Display(Name = "Исторически роман")]
        HistoricalNovel,

        [Display(Name = "Трилър")]
        Thriller,

        [Display(Name = "Криминален роман")]
        Crime,

        [Display(Name = "Хорър")]
        Horror,

        [Display(Name = "Приключенски")]
        Adventure,

        [Display(Name = "Драма")]
        Drama,

        [Display(Name = "Романтика")]
        Romance,

        [Display(Name = "Мистерия")]
        Mystery,

        [Display(Name = "Детска литература")]
        Children,

        [Display(Name = "Младежка литература")]
        YoungAdult,

        [Display(Name = "Нехудожествена литература")]
        NonFiction,

        [Display(Name = "Биографии и мемоари")]
        Biographies,

        [Display(Name = "Самоусъвършенстване")]
        SelfHelp,

        [Display(Name = "Наука и образование")]
        ScienceEducation
    }
}
