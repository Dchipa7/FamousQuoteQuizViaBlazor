namespace FamousQuoteQuiz.Domain.Entities;

public class Quote
{
    public int Id { get; set; }
    public string Text { get; set; } = null!;
    public string Author { get; set; } = null!;
    public ICollection<GameAnswer> GameAnswers { get; set; } = new List<GameAnswer>();
}
