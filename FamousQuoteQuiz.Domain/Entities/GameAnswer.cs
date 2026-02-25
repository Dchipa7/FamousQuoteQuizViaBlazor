using FamousQuoteQuiz.Domain.Enums;

namespace FamousQuoteQuiz.Domain.Entities;

public class GameAnswer
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int QuoteId { get; set; }
    public Quote Quote { get; set; } = null!;

    public QuizMode Mode { get; set; }

    // For Binary mode, UI shows: "ProposedAuthor?" + Yes/No
    public string? ProposedAuthor { get; set; }

    // For Binary: "Yes"/"No"
    // For MCQ: selected author name
    public string SelectedAnswer { get; set; } = null!;

    public bool IsCorrect { get; set; }
    public DateTime CreatedAt { get; set; }
}
