using FamousQuoteQuiz.Domain.Enums;

namespace FamousQuoteQuiz.Web.Models.Quiz;
public class QuizQuestionDto
{
    public int QuoteId { get; set; }
    public string QuoteText { get; set; } = null!;
    public QuizMode Mode { get; set; }

    // For Binary mode: "James Baldwin?"
    public string? ProposedAuthor { get; set; }

    // For MCQ mode: 3 authors
    public List<string> Options { get; set; } = new();
}
