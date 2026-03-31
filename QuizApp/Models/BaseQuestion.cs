namespace QuizApp.Models;

public abstract class BaseQuestion
{
    public string Category { get; }
    public string Type { get; }
    public string Difficulty { get; }
    public string Question { get; }

    protected BaseQuestion(string category, string type, string difficulty, string question)
    {
        Category = category;
        Type = type;
        Difficulty = difficulty;
        Question = question;
    }

    public abstract List<string> GetAllAnswers();
    public abstract string CorrectAnswer { get; }
}
