using QuizApp.Models;

namespace QuizApp;

public partial class Form1 : Form
{
    QuizApiClient? _client;
    List<QuizQuestion>? _questions;
    int nrQuestions = 5;
    int correctAnswers = 0;
    int currentQuestionIndex = 0;

    public Form1()
    {
        InitializeComponent();
    }

    override protected async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await ResetQuestions();
        lblScore.Text = $"Score: {correctAnswers}/{nrQuestions}";
        PopulateQuestion();
    }

    private void PopulateQuestion()
    {
        rbAnswerFour.Checked = false;
        rbAnswerOne.Checked = false;
        rbAnswerThree.Checked = false;
        rbAnswerTwo.Checked = false;

        var currentQuestion = _questions?[currentQuestionIndex++];
        if (currentQuestion == null)
        {
            throw new InvalidOperationException("No questions available.");
        }
        List<string> randomizedAnswers = RandomizeAnswers(currentQuestion);
        lblQuestion.Text = currentQuestion?.Question;
        
        rbAnswerOne.Text = randomizedAnswers[0];
        rbAnswerTwo.Text = randomizedAnswers[1];
        rbAnswerThree.Text = randomizedAnswers[2];
        rbAnswerFour.Text = randomizedAnswers[3];
    }

    private List<string> RandomizeAnswers(QuizQuestion currentQuestion)
    {
        List<string> allAnswers = [];
        allAnswers.Add(currentQuestion.CorrectAnswer);

        foreach (var answer in currentQuestion.IncorrectAnswers)
        {
            allAnswers.Add(answer);
        }

        return [.. allAnswers.OrderBy(a => Guid.NewGuid())];
    }

    private async Task ResetQuestions()
    {
        _questions = null;
        correctAnswers = 0;

        lblScore.Text = $"Score: {correctAnswers}/{nrQuestions}";

        if (_client is null)
            _client = QuizApiClient.Create();
        _questions = await _client.GetQuizQuestionsAsync();
    }

    private async void btnNext_Click(object sender, EventArgs e)
    {
        CheckIfCorrect();

        if (currentQuestionIndex >= nrQuestions)
        {
            MessageBox.Show($"Quiz completed! Your final score is {correctAnswers}/{nrQuestions}.");
            correctAnswers = 0;
            currentQuestionIndex = 0;
            await ResetQuestions();
        }

        PopulateQuestion();
    }

    private void CheckIfCorrect()
    {
        if (_questions is null)
        {
            throw new InvalidOperationException("Questions have not been loaded.");
        }

        var questionIndex = currentQuestionIndex - 1;
        if (questionIndex < 0 || questionIndex >= _questions.Count)
        {
            throw new InvalidOperationException("Current question index is out of range.");
        }

        var chosenAnswer = new[] { rbAnswerOne, rbAnswerTwo, rbAnswerThree, rbAnswerFour }
            .FirstOrDefault(rb => rb.Checked)?.Text;

        if (string.IsNullOrWhiteSpace(chosenAnswer))
        {
            return;
        }

        var currentQuestion = _questions[questionIndex];
        if (string.Equals(chosenAnswer, currentQuestion.CorrectAnswer, StringComparison.Ordinal))
        {
            correctAnswers++;
        }

        lblScore.Text = $"Score: {correctAnswers}/{nrQuestions}";
    }
}
