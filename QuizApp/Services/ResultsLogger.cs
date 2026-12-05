using System.Text.Json;
using QuizApp.Models;

namespace QuizApp.Services;

public static class ResultsLogger
{
    private const string ResultsFile = "quiz_results.json";

    public static async Task LogResultAsync(QuizResult result)
    {
        List<QuizResult> existing = new();
        if (File.Exists(ResultsFile))
        {
            try
            {
                var text = await File.ReadAllTextAsync(ResultsFile);
                existing = JsonSerializer.Deserialize<List<QuizResult>>(text) ?? new List<QuizResult>();
            }
            catch
            {
                existing = new List<QuizResult>();
            }
        }

        existing.Add(result);

        var options = new JsonSerializerOptions { WriteIndented = true };
        var outText = JsonSerializer.Serialize(existing, options);
        await File.WriteAllTextAsync(ResultsFile, outText);
    }
}
