using FamousQuoteQuiz.Domain.Enums;
using FamousQuoteQuiz.Web.Models.Admin;

namespace FamousQuoteQuiz.Web.Services.Admin;

public class AchievementListQuery
{
    public int? UserId { get; set; }                 
    public QuizMode? Mode { get; set; }             
    public bool? IsCorrect { get; set; }             
    public DateTime? FromUtc { get; set; }        
    public DateTime? ToUtc { get; set; }            
    public string SortBy { get; set; } = "CreatedAt";
    public SortDirection SortDir { get; set; } = SortDirection.Desc;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class AchievementRowDto
{
    public int Id { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public int UserId { get; set; }
    public string Username { get; set; } = null!;

    public int QuoteId { get; set; }
    public string QuoteText { get; set; } = null!;
    public string CorrectAuthor { get; set; } = null!;

    public QuizMode Mode { get; set; }
    public string SelectedAnswer { get; set; } = null!;
    public string? ProposedAuthor { get; set; }

    public bool IsCorrect { get; set; }
}

public class SimpleUserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
}
