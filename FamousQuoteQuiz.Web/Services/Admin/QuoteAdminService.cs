using FamousQuoteQuiz.Domain.Entities;
using FamousQuoteQuiz.Infrastructure.Persistence;
using FamousQuoteQuiz.Web.Models.Admin;
using Microsoft.EntityFrameworkCore;

namespace FamousQuoteQuiz.Web.Services.Admin;

public class QuoteAdminService : IQuoteAdminService
{
    private readonly AppDbContext _db;

    public QuoteAdminService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<QuoteRowDto>> GetQuotesAsync(QuoteListQuery query)
    {
        var q = _db.Quotes.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim();
            q = q.Where(x => x.Text.Contains(s) || x.Author.Contains(s));
        }

        q = (query.SortBy, query.SortDir) switch
        {
            ("Author", SortDirection.Asc) => q.OrderBy(x => x.Author),
            ("Author", SortDirection.Desc) => q.OrderByDescending(x => x.Author),
            ("Id", SortDirection.Desc) => q.OrderByDescending(x => x.Id),
            _ => q.OrderBy(x => x.Id),
        };

        var total = await q.CountAsync();

        var items = await q
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(x => new QuoteRowDto
            {
                Id = x.Id,
                Text = x.Text,
                Author = x.Author
            })
            .ToListAsync();

        return new PagedResult<QuoteRowDto>
        {
            Items = items,
            TotalCount = total,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<QuoteRowDto?> GetByIdAsync(int id)
    {
        return await _db.Quotes.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new QuoteRowDto { Id = x.Id, Text = x.Text, Author = x.Author })
            .FirstOrDefaultAsync();
    }

    public async Task<int> CreateAsync(UpsertQuoteDto dto)
    {
        var quote = new Quote
        {
            Text = dto.Text.Trim(),
            Author = dto.Author.Trim()
        };

        _db.Quotes.Add(quote);
        await _db.SaveChangesAsync();
        return quote.Id;
    }

    public async Task UpdateAsync(UpsertQuoteDto dto)
    {
        if (dto.Id is null) throw new ArgumentException("Id is required for update.");

        var quote = await _db.Quotes.FirstOrDefaultAsync(x => x.Id == dto.Id.Value)
                    ?? throw new InvalidOperationException("Quote not found.");

        quote.Text = dto.Text.Trim();
        quote.Author = dto.Author.Trim();
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var quote = await _db.Quotes.FirstOrDefaultAsync(x => x.Id == id)
                    ?? throw new InvalidOperationException("Quote not found.");

        _db.Quotes.Remove(quote);
        await _db.SaveChangesAsync();
    }
}
