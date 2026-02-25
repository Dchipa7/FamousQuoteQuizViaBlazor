using FamousQuoteQuiz.Domain.Entities;
using FamousQuoteQuiz.Domain.Enums;
using FamousQuoteQuiz.Infrastructure.Persistence;
using FamousQuoteQuiz.Web.Models.Quiz;
using Microsoft.EntityFrameworkCore;

namespace FamousQuoteQuiz.Web.Services
{
    public class QuizService : IQuizService
    {
        private readonly AppDbContext _db;
        private readonly Random _rnd = new();

        public QuizService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<QuizQuestionDto> GetNextQuestionAsync(int userId, QuizMode mode)
        {
            // Prefer quotes the user hasn't answered yet; fallback to any quote.
            var answeredQuoteIds = await _db.GameAnswers
                .Where(a => a.UserId == userId)
                .Select(a => a.QuoteId)
                .Distinct()
                .ToListAsync();

            var baseQuery = _db.Quotes.AsQueryable();

            var candidates = await baseQuery
                .Where(q => !answeredQuoteIds.Contains(q.Id))
                .ToListAsync();

            Quote quote;
            if (candidates.Count > 0)
            {
                quote = candidates[_rnd.Next(candidates.Count)];
            }
            else
            {
                var allQuotes = await baseQuery.ToListAsync();
                quote = allQuotes[_rnd.Next(allQuotes.Count)];
            }

            var dto = new QuizQuestionDto
            {
                QuoteId = quote.Id,
                QuoteText = quote.Text,
                Mode = mode
            };

            if (mode == QuizMode.MultipleChoice)
            {
                // 1 correct + 2 wrong authors (distinct), then shuffle.
                var wrongAuthors = await _db.Quotes
                    .Where(q => q.Id != quote.Id)
                    .Select(q => q.Author)
                    .Distinct()
                    .ToListAsync();

                // Ensure we can pick 2
                var twoWrong = wrongAuthors
                    .OrderBy(_ => _rnd.Next())
                    .Take(2)
                    .ToList();

                var options = new List<string> { quote.Author };
                options.AddRange(twoWrong);

                dto.Options = options.OrderBy(_ => _rnd.Next()).ToList();
            }
            else
            {
                // Binary mode: show either correct author or random wrong author (50/50).
                var showCorrect = _rnd.Next(2) == 0;

                if (showCorrect)
                {
                    dto.ProposedAuthor = quote.Author;
                }
                else
                {
                    var wrongAuthors = await _db.Quotes
                        .Where(q => q.Id != quote.Id)
                        .Select(q => q.Author)
                        .Distinct()
                        .ToListAsync();

                    dto.ProposedAuthor = wrongAuthors.Count > 0
                        ? wrongAuthors[_rnd.Next(wrongAuthors.Count)]
                        : quote.Author;
                }

                dto.Options = new List<string> { "Yes", "No" };
            }

            return dto;
        }

        public async Task<AnswerResultDto> SubmitAnswerAsync(SubmitAnswerDto dto)
        {
            var quote = await _db.Quotes.FirstAsync(q => q.Id == dto.QuoteId);
            var correctAuthor = quote.Author;

            bool isCorrect;
            string? proposedAuthor = null;

            if (dto.Mode == QuizMode.MultipleChoice)
            {
                isCorrect = string.Equals(dto.SelectedAnswer, correctAuthor, StringComparison.OrdinalIgnoreCase);
            }
            else
            {
                // Binary: SelectedAnswer is Yes/No meaning "ProposedAuthor is correct?".
                // We need ProposedAuthor used in the question; easiest: re-derive by reading last question is hard.
                // So for binary mode we store ProposedAuthor from UI in SelectedAnswer? We'll handle this via UI:
                // SelectedAnswer = "Yes|<ProposedAuthor>" or "No|<ProposedAuthor>"
                // (see Quiz.razor code below)

                var parts = dto.SelectedAnswer.Split('|', 2);
                var yesNo = parts[0];
                proposedAuthor = parts.Length > 1 ? parts[1] : null;

                var proposedIsCorrect = proposedAuthor != null &&
                                        string.Equals(proposedAuthor, correctAuthor, StringComparison.OrdinalIgnoreCase);

                isCorrect = (yesNo.Equals("Yes", StringComparison.OrdinalIgnoreCase) && proposedIsCorrect)
                            || (yesNo.Equals("No", StringComparison.OrdinalIgnoreCase) && !proposedIsCorrect);
            }

            var answer = new GameAnswer
            {
                UserId = dto.UserId,
                QuoteId = dto.QuoteId,
                Mode = dto.Mode,
                ProposedAuthor = proposedAuthor,
                SelectedAnswer = dto.SelectedAnswer,
                IsCorrect = isCorrect,
                CreatedAt = DateTime.UtcNow
            };

            _db.GameAnswers.Add(answer);
            await _db.SaveChangesAsync();

            return new AnswerResultDto
            {
                IsCorrect = isCorrect,
                CorrectAuthor = correctAuthor
            };
        }
    }
}
