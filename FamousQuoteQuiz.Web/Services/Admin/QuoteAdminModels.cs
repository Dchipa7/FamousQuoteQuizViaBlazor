using FamousQuoteQuiz.Web.Models.Admin;

namespace FamousQuoteQuiz.Web.Services.Admin;

public class QuoteListQuery
{
    public string? Search { get; set; } 
    public string SortBy { get; set; } = "Id";
    public SortDirection SortDir { get; set; } = SortDirection.Asc;

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class QuoteRowDto
{
    public int Id { get; set; }
    public string Text { get; set; } = null!;
    public string Author { get; set; } = null!;
}

public class UpsertQuoteDto
{
    public int? Id { get; set; } 
    public string Text { get; set; } = null!;
    public string Author { get; set; } = null!;
}
