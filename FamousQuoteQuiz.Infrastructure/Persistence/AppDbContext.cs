using FamousQuoteQuiz.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FamousQuoteQuiz.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Quote> Quotes => Set<Quote>();
    public DbSet<GameAnswer> GameAnswers => Set<GameAnswer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
            e.Property(x => x.Username).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.Username).IsUnique();
        });

        modelBuilder.Entity<Quote>(e =>
        {
            e.Property(x => x.Text).HasMaxLength(1000).IsRequired();
            e.Property(x => x.Author).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<GameAnswer>(e =>
        {
            e.Property(x => x.SelectedAnswer).HasMaxLength(200).IsRequired();
            e.Property(x => x.ProposedAuthor).HasMaxLength(200);

            e.HasOne(x => x.User)
             .WithMany(u => u.GameAnswers)
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Quote)
             .WithMany(q => q.GameAnswers)
             .HasForeignKey(x => x.QuoteId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        var now = new DateTime(2026, 2, 24, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Username = "admin", IsDisabled = false, CreatedAt = now },
            new User { Id = 2, Username = "testuser", IsDisabled = false, CreatedAt = now }
        );

        modelBuilder.Entity<Quote>().HasData(
            new Quote { Id = 1, Text = "Be yourself; everyone else is already taken.", Author = "Oscar Wilde" },
            new Quote { Id = 2, Text = "In the middle of difficulty lies opportunity.", Author = "Albert Einstein" },
            new Quote { Id = 3, Text = "I think, therefore I am.", Author = "René Descartes" },
            new Quote { Id = 4, Text = "The only thing we have to fear is fear itself.", Author = "Franklin D. Roosevelt" },
            new Quote { Id = 5, Text = "That's one small step for man, one giant leap for mankind.", Author = "Neil Armstrong" },
            new Quote { Id = 6, Text = "The unexamined life is not worth living.", Author = "Socrates" },
            new Quote { Id = 7, Text = "If you tell the truth, you don't have to remember anything.", Author = "Mark Twain" },
            new Quote { Id = 8, Text = "Life is what happens when you're busy making other plans.", Author = "John Lennon" },
            new Quote { Id = 9, Text = "Simplicity is the ultimate sophistication.", Author = "Leonardo da Vinci" },
            new Quote { Id = 10, Text = "Not everything that is faced can be changed, but nothing can be changed until it is faced.", Author = "James Baldwin" }
        );
    }
}
