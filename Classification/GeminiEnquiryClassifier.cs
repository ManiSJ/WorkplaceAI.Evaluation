
using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace WorkplaceAI.Evaluation.Classification;

public sealed class GeminiEnquiryClassifier : IEnquiryClassifier
{
    private static readonly HttpClient HttpClient = new();

    private readonly string _apiKey;
    private readonly string _model;

    public GeminiEnquiryClassifier(
        string apiKey,
        string model = "gemini-3.1-flash-lite")
    {
        _apiKey = apiKey;
        _model = model;
    }

    public async Task<string> ClassifyAsync(
        string enquiry,
        CancellationToken cancellationToken = default)
    {
        string prompt = $$"""
            Classify the workplace enquiry into exactly one category:
            Pay, Leave, Dismissal, WorkingHours, or Other.

            Category definitions:
            - Pay: wages, pay rates, payslips or overtime payments.
            - Leave: annual leave, sick leave or other leave.
            - Dismissal: termination or dismissal from employment.
            - WorkingHours: rosters, working hours or breaks.
            - Other: enquiries that do not fit the categories above.

            Return only the category name.
            Do not provide legal advice.

            Enquiry:
            {{enquiry}}
            """;

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            },
            generationConfig = new
            {
                maxOutputTokens = 20
            }
        };

        string url =
            $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent";

        using var request = new HttpRequestMessage(
            HttpMethod.Post, url);

        request.Headers.Add("x-goog-api-key", _apiKey);
        request.Content = JsonContent.Create(requestBody);

        using var response = await HttpClient.SendAsync(
            request, cancellationToken);

        string responseJson = await response.Content.ReadAsStringAsync(
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Gemini API error: {(int)response.StatusCode} " +
                $"{response.ReasonPhrase}. Response: {responseJson}");
        }

        using var document = JsonDocument.Parse(responseJson);

        string answer = document.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")
            .EnumerateArray()
            .Select(part => part.TryGetProperty("text", out var text)
                ? text.GetString()
                : null)
            .FirstOrDefault(text => !string.IsNullOrWhiteSpace(text))
            ?.Trim() ?? string.Empty;

        string[] allowedCategories =
        [
            "Pay", "Leave", "Dismissal", "WorkingHours", "Other"
        ];

        string? category = allowedCategories.FirstOrDefault(
            item => string.Equals(
                item, answer, StringComparison.OrdinalIgnoreCase));

        return category ?? "Unknown";
    }
}
