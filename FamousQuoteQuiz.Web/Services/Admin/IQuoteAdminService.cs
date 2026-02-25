using FamousQuoteQuiz.Web.Models.Admin;

namespace FamousQuoteQuiz.Web.Services.Admin;
public interface IQuoteAdminService
{
    Task<PagedResult<QuoteRowDto>> GetQuotesAsync(QuoteListQuery query);
    Task<QuoteRowDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(UpsertQuoteDto dto);
    Task UpdateAsync(UpsertQuoteDto dto);
    Task DeleteAsync(int id);
}
