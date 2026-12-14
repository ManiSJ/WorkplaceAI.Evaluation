
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using OpenAI.Chat;

namespace WorkplaceAI.Evaluation.Classification;

public sealed class ChatGptEnquiryClassifier : IEnquiryClassifier
{
    private readonly ChatClient _client;

    public ChatGptEnquiryClassifier(string apiKey)
    {
        _client = new ChatClient(
            model: "gpt-4o-mini",
            apiKey: apiKey);
    }

    public async Task<string> ClassifyAsync(
        string enquiry,
        CancellationToken cancellationToken = default)
    {
        string prompt = $"""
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
            {enquiry}
            """;

        var completion = await _client.CompleteChatAsync(
            [
                new SystemChatMessage(
                    "You are a workplace enquiry classification assistant. " +
                    "Follow the classification instructions exactly."),
                new UserChatMessage(prompt)
            ],
            cancellationToken: cancellationToken);

        string answer = completion.Value.Content.FirstOrDefault()?.Text
            ?.Trim() ?? string.Empty;

        string[] allowedCategories =
        [
            "Pay", "Leave", "Dismissal", "WorkingHours", "Other"
        ];

        string? category = allowedCategories.FirstOrDefault(
            item => string.Equals(
                item,
                answer,
                StringComparison.OrdinalIgnoreCase));

        return category ?? "Unknown";
    }
}
