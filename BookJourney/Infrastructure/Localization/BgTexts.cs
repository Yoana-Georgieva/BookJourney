namespace BookJourney.Infrastructure.Localization
{
    public static class BgTexts
    {

        // REGISTER - LABELS
        public const string Register_EmailLabel = "Имейл";
        public const string Register_PasswordLabel = "Парола";
        public const string Register_ConfirmPasswordLabel = "Потвърди парола";

        // REGISTER - VALIDATION
        public const string Register_EmailRequired =
            "Имейлът е задължителен.";

        public const string Register_EmailInvalid =
            "Моля, въведи валиден имейл адрес.";

        public const string Register_PasswordRequired =
            "Паролата е задължителна.";

        public const string Register_PasswordLength =
            "Паролата трябва да е между {1} и {2} символа.";

        public const string Register_ConfirmPasswordRequired =
            "Потвърждението на паролата е задължително.";

        public const string Register_PasswordsMismatch =
            "Паролите не съвпадат.";

        // REGISTER - EMAIL
        public const string Register_EmailConfirmSubject =
            "Потвърди имейла си";

        public const string Register_EmailConfirmBodyHtml =
            "Моля, потвърди акаунта си като <a href='{0}'>натиснеш тук</a>.";

        // REGISTER - LOGS
        public const string Register_LogUserCreated =
            "Създаден е нов потребителски акаунт с парола.";

        //LOGIN 
        // LOGIN - LABELS
        public const string Login_EmailLabel = "Имейл";
        public const string Login_PasswordLabel = "Парола";
        public const string Login_RememberMeLabel = "Запомни ме?";

        // LOGIN - VALIDATION
        public const string Login_EmailRequired = "Имейлът е задължителен.";
        public const string Login_EmailInvalid = "Моля, въведи валиден имейл адрес.";
        public const string Login_PasswordRequired = "Паролата е задължителна.";

        // LOGIN - OTHER
        public const string Login_InvalidAttempt = "Невалиден опит за вход.";

        // REVIEW
        public const string Review_BookRequired =
            "Моля, изберете книга.";

        public const string Review_TextRequired =
            "Моля, въведете текст на ревюто.";

        public const string Review_TextLength =
            "Рецензията трябва да бъде между {1} и {2} символа.";

        public const string Review_NoRating =
            "Моля, въведете оценка за книгата";

        // USER BOOK
        public const string UserBook_BookRequired =
            "Моля, изберете книга.";

        public const string UserBook_StatusRequired =
            "Моля, изберете статус.";

        public const string PagesRead_Required =
       "Моля, въведете брой прочетени страници.";

        public const string UserBook_PagesReadRange =
            "Прочетените страници трябва да бъдат между 1 и {1} (общ брой страници на книгата).";

        // NOTE
        public const string Note_BookRequired =
            "Моля, изберете книга.";

        public const string Note_ContentRequired =
            "Моля, въведете съдържание на бележката.";

        public const string Note_ContentLength =
            "Съдържанието на бележката трябва да бъде между {1} и {2} символа.";

        public const string Note_PageRange =
            "Страницата трябва да бъде между 1 и {1} (общ брой страници на книгата).";

        public const string Note_PageRequired =
            "Моля, въведете страница.";


        // BOOK
        public const string Book_TitleRequired =
            "Полето {0} е задължително.";

        public const string Book_TitleMaxLength =
            "Заглавието на книгата може да е до {1} символа.";

        public const string Book_AuthorRequired =
            "Полето {0} е задължително.";

        public const string Book_AuthorMaxLength =
            "Името на автора може да е до {1} символа.";

        public const string Book_GenreRequired =
            "Полето {0} е задължително.";

        public const string Book_TotalPagesRequired =
            "Полето {0} е задължително.";

        public const string Book_TotalPagesRange =
            "{0} трябва да бъде между {1} и {2}.";

    }
}
