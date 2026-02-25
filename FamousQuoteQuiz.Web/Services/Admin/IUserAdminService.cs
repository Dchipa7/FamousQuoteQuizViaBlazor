using FamousQuoteQuiz.Web.Models.Admin;

namespace FamousQuoteQuiz.Web.Services.Admin;

public interface IUserAdminService
{
    Task<PagedResult<UserRowDto>> GetUsersAsync(UserListQuery query);
    Task<UserRowDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(UpsertUserDto dto);
    Task UpdateAsync(UpsertUserDto dto);
    Task SetDisabledAsync(int id, bool disabled);
    Task DeleteAsync(int id);
}
