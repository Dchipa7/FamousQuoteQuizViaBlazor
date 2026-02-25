using FamousQuoteQuiz.Web.Models.Admin;

namespace FamousQuoteQuiz.Web.Services.Admin;

public interface IAchievementAdminService
{
    Task<List<SimpleUserDto>> GetUsersForFilterAsync();
    Task<PagedResult<AchievementRowDto>> GetAchievementsAsync(AchievementListQuery query);
}
