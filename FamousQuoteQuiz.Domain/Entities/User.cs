namespace FamousQuoteQuiz.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public bool IsDisabled { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<GameAnswer> GameAnswers { get; set; } = new List<GameAnswer>();
}
