using QuizApp.Integration;
using QuizApp.Models;
using System.Net;
using System.Net.Http.Json;
using System.Linq;

namespace QuizApp;

public class QuizApiClient : IDisposable
{
    private readonly HttpClient httpClient;

    public QuizApiClient(HttpClient httpClient)
    {
        this.httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public static QuizApiClient Create()
    {
        var httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://opentdb.com/"),
            Timeout = TimeSpan.FromSeconds(30)
        };

        return new QuizApiClient(httpClient);
    }

    public void Dispose() => httpClient.Dispose();

    public async Task<List<BaseQuestion>> GetQuizQuestionsAsync()
    {
        var url = "api.php?amount=5&difficulty=easy&type=multiple";

        var response = await httpClient.GetAsync(url);

        response.EnsureSuccessStatusCode();

        var quizResult = await response.Content.ReadFromJsonAsync<OpenTriviaQuizResponse>();

        if (quizResult is null || quizResult.ResponseCode != 0)
        {
            throw new InvalidOperationException("Failed to fetch quiz questions from the API.");
        }

        var result = new List<BaseQuestion>();

        foreach (var item in quizResult.Results)
        {
            result.Add(new Models.MultipleChoiceQuestion(
                WebUtility.HtmlDecode(item.Category),
                WebUtility.HtmlDecode(item.Type),
                WebUtility.HtmlDecode(item.Difficulty),
                WebUtility.HtmlDecode(item.Question),
                WebUtility.HtmlDecode(item.CorrectAnswer),
                item.IncorrectAnswers.Select(o => WebUtility.HtmlDecode(o)).ToList()
            ));
        }

        return result;
    }
}
