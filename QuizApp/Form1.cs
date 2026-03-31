using System.Linq;
using QuizApp.Services;
using QuizApp.Models;

namespace QuizApp
{
    public partial class Form1 : Form
    {
        QuizApiClient? _client;
        List<BaseQuestion>? _questions;
        int _currentIndex = -1;
        int _score = 0;
        System.Windows.Forms.Timer? _timer;
        int _timeLeft = 15; // seconds per question

        public Form1()
        {
            InitializeComponent();
            // initial UI state
            SetAnswersEnabled(false);
            buttonNext.Enabled = false;
            labelScore.Text = "Poäng: 0";
            labelTimer.Text = "Tid: 0s";
        }

        override protected void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            _client = QuizApiClient.Create();
        }

        private async void buttonStart_Click(object sender, EventArgs e)
        {
            try
            {
                buttonStart.Enabled = false;
                labelQuestion.Text = "Hämtar frågor...";
                _questions = await _client!.GetQuizQuestionsAsync();
                _currentIndex = -1;
                _score = 0;
                labelScore.Text = "Poäng: 0";
                buttonNext.Enabled = true;
                SetAnswersEnabled(false);
                StartTimer();
                await NextQuestion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kunde inte hämta frågor: " + ex.Message, "Fel", MessageBoxButtons.OK, MessageBoxIcon.Error);
                buttonStart.Enabled = true;
            }
        }

        private void StartTimer()
        {
            _timer ??= new System.Windows.Forms.Timer();
            _timer.Interval = 1000;
            _timer.Tick -= Timer_Tick;
            _timer.Tick += Timer_Tick;
            _timeLeft = 15;
            labelTimer.Text = $"Tid: {_timeLeft}s";
            _timer.Start();
        }

        private void StopTimer()
        {
            if (_timer != null)
            {
                _timer.Stop();
            }
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            _timeLeft--;
            labelTimer.Text = $"Tid: {_timeLeft}s";
            if (_timeLeft <= 0)
            {
                // time out for current question
                SetAnswersEnabled(false);
                buttonNext.Enabled = true;
                StopTimer();
            }
        }

        private void SetAnswersEnabled(bool enabled)
        {
            buttonAnswer1.Enabled = enabled;
            buttonAnswer2.Enabled = enabled;
            buttonAnswer3.Enabled = enabled;
            buttonAnswer4.Enabled = enabled;
        }

        private void ShowQuestion(BaseQuestion question)
        {
            labelQuestion.Text = question.Question;
            // combine correct + incorrect and shuffle
            var answers = new List<string>(question.GetAllAnswers());
            var rnd = new Random();
            answers = answers.OrderBy(_ => rnd.Next()).ToList();

            buttonAnswer1.Text = answers.ElementAtOrDefault(0) ?? string.Empty;
            buttonAnswer2.Text = answers.ElementAtOrDefault(1) ?? string.Empty;
            buttonAnswer3.Text = answers.ElementAtOrDefault(2) ?? string.Empty;
            buttonAnswer4.Text = answers.ElementAtOrDefault(3) ?? string.Empty;

            // store correct answer in Tag of one button for easy check
            foreach (var btn in new[] { buttonAnswer1, buttonAnswer2, buttonAnswer3, buttonAnswer4 })
            {
                btn.Tag = btn.Text == question.CorrectAnswer;
            }

            SetAnswersEnabled(true);
            buttonNext.Enabled = false;
            _timeLeft = 15;
            labelTimer.Text = $"Tid: {_timeLeft}s";
            _timer?.Start();
        }

        private async Task NextQuestion()
        {
            if (_questions == null || _questions.Count == 0)
            {
                labelQuestion.Text = "Inga frågor tillgängliga.";
                return;
            }

            _currentIndex++;
            if (_currentIndex >= _questions.Count)
            {
                // quiz finished
                StopTimer();
                SetAnswersEnabled(false);
                buttonNext.Enabled = false;
                labelQuestion.Text = $"Quiz klart! Din poäng: {_score}/{_questions.Count}";
                buttonStart.Enabled = true;
                // log result to file
                try
                {
                    var questionsText = _questions.Select(q => q.Question).ToList();
                    var result = new QuizResult(DateTime.UtcNow, _score, _questions.Count, questionsText);
                    await ResultsLogger.LogResultAsync(result);
                }
                catch
                {
                    // ignore logging errors for now
                }
                return;
            }

            ShowQuestion(_questions[_currentIndex]);
        }

        private void answerButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;
            // prevent double answers
            SetAnswersEnabled(false);
            buttonNext.Enabled = true;
            StopTimer();

            var isCorrect = btn.Tag as bool? == true;
            if (isCorrect)
            {
                _score++;
                labelScore.Text = $"Poäng: {_score}";
                btn.BackColor = Color.LightGreen;
            }
            else
            {
                btn.BackColor = Color.LightCoral;
                // highlight correct button
                foreach (var b in new[] { buttonAnswer1, buttonAnswer2, buttonAnswer3, buttonAnswer4 })
                {
                    if (b.Tag as bool? == true)
                    {
                        b.BackColor = Color.LightGreen;
                    }
                }
            }
        }

        private async void buttonNext_Click(object sender, EventArgs e)
        {
            // reset button colors
            foreach (var b in new[] { buttonAnswer1, buttonAnswer2, buttonAnswer3, buttonAnswer4 })
            {
                b.BackColor = SystemColors.Control;
            }

            await NextQuestion();
        }
    }
}
