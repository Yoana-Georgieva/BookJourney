namespace BookJourney.ViewModels
{
    public class AdminUserListItemVM
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsBlocked { get; set; }
    }
}
