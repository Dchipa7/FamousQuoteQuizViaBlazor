using FamousQuoteQuiz.Infrastructure.Persistence;
using FamousQuoteQuiz.Web.Models.Admin;
using Microsoft.EntityFrameworkCore;

namespace FamousQuoteQuiz.Web.Services.Admin;

public class AchievementAdminService : IAchievementAdminService
{
    private readonly AppDbContext _db;

    public AchievementAdminService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<SimpleUserDto>> GetUsersForFilterAsync()
    {
        return await _db.Users.AsNoTracking()
            .OrderBy(u => u.Username)
            .Select(u => new SimpleUserDto { Id = u.Id, Username = u.Username })
            .ToListAsync();
    }

    public async Task<PagedResult<AchievementRowDto>> GetAchievementsAsync(AchievementListQuery query)
    {
        var q = _db.GameAnswers.AsNoTracking()
            .Include(a => a.User)
            .Include(a => a.Quote)
            .AsQueryable();

        if (query.UserId.HasValue)
            q = q.Where(a => a.UserId == query.UserId.Value);

        if (query.Mode.HasValue)
            q = q.Where(a => a.Mode == query.Mode.Value);

        if (query.IsCorrect.HasValue)
            q = q.Where(a => a.IsCorrect == query.IsCorrect.Value);

        if (query.FromUtc.HasValue)
            q = q.Where(a => a.CreatedAt >= query.FromUtc.Value);

        if (query.ToUtc.HasValue)
            q = q.Where(a => a.CreatedAt <= query.ToUtc.Value);

        q = (query.SortBy, query.SortDir) switch
        {
            ("Username", SortDirection.Asc) => q.OrderBy(x => x.User.Username).ThenBy(x => x.CreatedAt),
            ("Username", SortDirection.Desc) => q.OrderByDescending(x => x.User.Username).ThenByDescending(x => x.CreatedAt),
            ("CreatedAt", SortDirection.Asc) => q.OrderBy(x => x.CreatedAt),
            _ => q.OrderByDescending(x => x.CreatedAt)
        };

        var total = await q.CountAsync();

        var items = await q
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(a => new AchievementRowDto
            {
                Id = a.Id,
                CreatedAtUtc = a.CreatedAt,

                UserId = a.UserId,
                Username = a.User.Username,

                QuoteId = a.QuoteId,
                QuoteText = a.Quote.Text,
                CorrectAuthor = a.Quote.Author,

                Mode = a.Mode,
                SelectedAnswer = a.SelectedAnswer,
                ProposedAuthor = a.ProposedAuthor,

                IsCorrect = a.IsCorrect
            })
            .ToListAsync();

        return new PagedResult<AchievementRowDto>
        {
            Items = items,
            TotalCount = total,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }
}
