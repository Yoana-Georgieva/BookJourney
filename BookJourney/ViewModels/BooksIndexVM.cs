using BookJourney.Enums;
using BookJourney.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

public class BooksIndexVM
{
    public List<Book> Books { get; set; } = new();

    public int Page { get; set; }
    public int PageSize { get; set; }

    public int TotalCount { get; set; }
    public int TotalPages { get; set; }

    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;

    // ✅ Филтри
    public Genre? Genre { get; set; }
    public ReadingStatus? Status { get; set; }

    // ✅ Dropdown списъци
    public List<SelectListItem> Genres { get; set; } = new();
    public List<SelectListItem> Statuses { get; set; } = new();
 
    public BookSort Sort { get; set; }
    public List<SelectListItem> SortOptions { get; set; } = new();

    public string? Search { get; set; }
}
