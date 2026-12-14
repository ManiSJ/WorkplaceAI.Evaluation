using System.Threading;
using System.Threading.Tasks;

namespace WorkplaceAI.Evaluation.Classification;

public sealed class RulesBasedClassifier : IEnquiryClassifier
{
    private static readonly Dictionary<string, string[]> Rules =
        new()
        {
            ["Pay"] =
            [
                "underpaid", "pay rate", "wages",
                "salary", "payslip", "overtime"
            ],

            ["Leave"] =
            [
                "annual leave", "sick leave",
                "personal leave", "leave balance"
            ],

            ["Dismissal"] =
            [
                "dismissed", "fired", "terminated",
                "unfair dismissal", "sacked"
            ],

            ["WorkingHours"] =
            [
                "working hours", "roster",
                "shift", "breaks", "hours worked"
            ]
        };

    public string Classify(string enquiry)
    {
        if (string.IsNullOrWhiteSpace(enquiry))
            return "Unknown";

        var text = enquiry.ToLowerInvariant();

        foreach (var rule in Rules)
        {
            if (rule.Value.Any(keyword =>
                    text.Contains(keyword)))
            {
                return rule.Key;
            }
        }

        return "Other";
    }

    public Task<string> ClassifyAsync(
    string enquiry,
    CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Classify(enquiry));
    }
}
