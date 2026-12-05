namespace QuizApp.Models;

public class MultipleChoiceQuestion : BaseQuestion
{
    public List<string> IncorrectAnswers { get; }
    public override string CorrectAnswer { get; }

    public MultipleChoiceQuestion(string category, string type, string difficulty, string question, string correctAnswer, List<string> incorrectAnswers)
        : base(category, type, difficulty, question)
    {
        CorrectAnswer = correctAnswer;
        IncorrectAnswers = incorrectAnswers ?? new List<string>();
    }

    public override List<string> GetAllAnswers()
    {
        var all = new List<string>(IncorrectAnswers);
        all.Add(CorrectAnswer);
        return all;
    }
}
