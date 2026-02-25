using FamousQuoteQuiz.Domain.Enums;

namespace FamousQuoteQuiz.Web.State;

public class AppState
{
    public int SelectedUserId { get; set; } = 1; 
    public QuizMode Mode { get; set; } = QuizMode.Binary;
}
