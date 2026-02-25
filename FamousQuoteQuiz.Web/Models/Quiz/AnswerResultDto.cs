namespace FamousQuoteQuiz.Web.Models.Quiz;
public class AnswerResultDto
{
    public bool IsCorrect { get; set; }
    public string CorrectAuthor { get; set; } = null!;
}
