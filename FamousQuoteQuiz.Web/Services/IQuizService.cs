using FamousQuoteQuiz.Domain.Enums;
using FamousQuoteQuiz.Web.Models.Quiz;

namespace FamousQuoteQuiz.Web.Services;

public interface IQuizService
{
    Task<QuizQuestionDto> GetNextQuestionAsync(int userId, QuizMode mode);
    Task<AnswerResultDto> SubmitAnswerAsync(SubmitAnswerDto dto);
}
