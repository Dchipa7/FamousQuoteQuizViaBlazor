using FamousQuoteQuiz.Domain.Enums;

namespace FamousQuoteQuiz.Web.Models.Quiz;

public class SubmitAnswerDto
{
    public int UserId { get; set; }
    public int QuoteId { get; set; }
    public QuizMode Mode { get; set; }

    // Binary: "Yes" / "No"
    // MCQ: selected author string
    public string SelectedAnswer { get; set; } = null!;
}
