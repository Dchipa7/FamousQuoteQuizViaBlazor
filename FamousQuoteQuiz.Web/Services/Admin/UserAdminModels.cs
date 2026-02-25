using FamousQuoteQuiz.Web.Models.Admin;

namespace FamousQuoteQuiz.Web.Services.Admin;

public class UserListQuery
{
    public string? Search { get; set; }
    public bool? IsDisabled { get; set; } 
    public string SortBy { get; set; } = "CreatedAt"; 
    public SortDirection SortDir { get; set; } = SortDirection.Desc;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class UserRowDto
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public bool IsDisabled { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UpsertUserDto
{
    public int? Id { get; set; } 
    public string Username { get; set; } = null!;
}