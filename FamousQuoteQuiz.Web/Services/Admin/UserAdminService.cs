using FamousQuoteQuiz.Domain.Entities;
using FamousQuoteQuiz.Infrastructure.Persistence;
using FamousQuoteQuiz.Web.Models.Admin;
using Microsoft.EntityFrameworkCore;

namespace FamousQuoteQuiz.Web.Services.Admin;

public class UserAdminService : IUserAdminService
{
    private readonly AppDbContext _db;

    public UserAdminService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<UserRowDto>> GetUsersAsync(UserListQuery query)
    {
        var q = _db.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim();
            q = q.Where(u => u.Username.Contains(s));
        }

        if (query.IsDisabled.HasValue)
            q = q.Where(u => u.IsDisabled == query.IsDisabled.Value);

        q = (query.SortBy, query.SortDir) switch
        {
            ("Username", SortDirection.Asc) => q.OrderBy(x => x.Username),
            ("Username", SortDirection.Desc) => q.OrderByDescending(x => x.Username),
            ("CreatedAt", SortDirection.Asc) => q.OrderBy(x => x.CreatedAt),
            _ => q.OrderByDescending(x => x.CreatedAt)
        };

        var total = await q.CountAsync();

        var items = await q
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(u => new UserRowDto
            {
                Id = u.Id,
                Username = u.Username,
                IsDisabled = u.IsDisabled,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();

        return new PagedResult<UserRowDto>
        {
            Items = items,
            TotalCount = total,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<UserRowDto?> GetByIdAsync(int id)
    {
        return await _db.Users.AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => new UserRowDto
            {
                Id = u.Id,
                Username = u.Username,
                IsDisabled = u.IsDisabled,
                CreatedAt = u.CreatedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<int> CreateAsync(UpsertUserDto dto)
    {
        var username = dto.Username.Trim();

        var exists = await _db.Users.AnyAsync(u => u.Username == username);
        if (exists) throw new InvalidOperationException("Username already exists.");

        var user = new User
        {
            Username = username,
            IsDisabled = false,
            CreatedAt = DateTime.UtcNow
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user.Id;
    }

    public async Task UpdateAsync(UpsertUserDto dto)
    {
        if (dto.Id is null) throw new ArgumentException("Id is required for update.");

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == dto.Id.Value)
                   ?? throw new InvalidOperationException("User not found.");

        var username = dto.Username.Trim();

        var exists = await _db.Users.AnyAsync(u => u.Username == username && u.Id != user.Id);
        if (exists) throw new InvalidOperationException("Username already exists.");

        user.Username = username;
        await _db.SaveChangesAsync();
    }

    public async Task SetDisabledAsync(int id, bool disabled)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id)
                   ?? throw new InvalidOperationException("User not found.");

        user.IsDisabled = disabled;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id)
                   ?? throw new InvalidOperationException("User not found.");

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
    }
}
