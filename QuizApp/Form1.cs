using QuizApp.Models;

namespace QuizApp;

public partial class Form1 : Form
{
    private const int QuestionCount = 5;

    private QuizApiClient? _client;
    private List<QuizQuestion>? _questions;
    private QuizQuestion? _currentQuestion;
    private int _currentQuestionIndex;
    private int _correctAnswers;

    public Form1()
    {
        InitializeComponent();
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await ResetQuizAsync();
        ShowNextQuestion();
    }

    private async void btnNext_Click(object sender, EventArgs e)
    {
        CheckAnswer();

        if (_currentQuestionIndex >= QuestionCount)
        {
            MessageBox.Show($"Quiz completed! Your final score is {_correctAnswers}/{QuestionCount}.");
            await ResetQuizAsync();
        }

        ShowNextQuestion();
    }

    private void ShowNextQuestion()
    {
        ClearAnswerSelection();

        _currentQuestion = (_questions?[_currentQuestionIndex++]) ?? throw new InvalidOperationException("No questions available.");
        var answers = RandomizeAnswers(_currentQuestion);

        lblQuestion.Text = _currentQuestion.Question;
        rbAnswerOne.Text = answers[0];
        rbAnswerTwo.Text = answers[1];
        rbAnswerThree.Text = answers[2];
        rbAnswerFour.Text = answers[3];
    }

    private void ClearAnswerSelection()
    {
        rbAnswerOne.Checked = false;
        rbAnswerTwo.Checked = false;
        rbAnswerThree.Checked = false;
        rbAnswerFour.Checked = false;
    }

    private void CheckAnswer()
    {
        if (_currentQuestion is null)
        {
            return;
        }

        var selectedAnswer = GetSelectedAnswer();
        if (selectedAnswer is null)
        {
            return;
        }

        if (string.Equals(selectedAnswer, _currentQuestion.CorrectAnswer, StringComparison.Ordinal))
        {
            _correctAnswers++;
        }

        UpdateScoreDisplay();
    }

    private string? GetSelectedAnswer()
    {
        RadioButton[] answerButtons = [rbAnswerOne, rbAnswerTwo, rbAnswerThree, rbAnswerFour];
        return answerButtons.FirstOrDefault(rb => rb.Checked)?.Text;
    }

    private void UpdateScoreDisplay()
    {
        lblScore.Text = $"Score: {_correctAnswers}/{QuestionCount}";
    }

    private async Task ResetQuizAsync()
    {
        _questions = null;
        _currentQuestion = null;
        _currentQuestionIndex = 0;
        _correctAnswers = 0;

        UpdateScoreDisplay();

        _client ??= QuizApiClient.Create();
        _questions = await _client.GetQuizQuestionsAsync();
    }

    private static List<string> RandomizeAnswers(QuizQuestion question)
    {
        List<string> answers = [question.CorrectAnswer, .. question.IncorrectAnswers];
        return [.. answers.OrderBy(_ => Guid.NewGuid())];
    }
}
