namespace QuizApp.Models;

public record QuizResult(DateTime Timestamp, int Score, int TotalQuestions, List<string> Questions);