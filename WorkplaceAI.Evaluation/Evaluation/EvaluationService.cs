using Newtonsoft.Json;
using WorkplaceAI.Evaluation.Classification;

namespace WorkplaceAI.Evaluation.Evaluation;

public sealed class EvaluationService
{
    private readonly RulesBasedClassifier _ruleBasedClassifier;

    public EvaluationService(RulesBasedClassifier classifier)
    {
        _ruleBasedClassifier = classifier;
    }

    public async Task<EvaluationReport> EvaluateAsync(
        CancellationToken cancellationToken = default)
    {
        var filePath = Path.Combine(
            AppContext.BaseDirectory,
            "Evaluation",
            "evaluation-dataset.json");

        string json = await File.ReadAllTextAsync(filePath);

        List<EvaluationCase> cases = JsonConvert.DeserializeObject<List<EvaluationCase>>(json)
                                            ?? throw new InvalidOperationException(
                                                "The evaluation dataset is empty or invalid.");

        if (cases.Count == 0)
        {
            throw new InvalidOperationException(
                "The evaluation dataset contains no cases.");
        }

        var results = cases.Select(item =>
        {
            var predicted = _ruleBasedClassifier.Classify(item.Enquiry);

            return new EvaluationResult
            {
                Id = item.Id,
                Enquiry = item.Enquiry,
                ExpectedCategory = item.ExpectedCategory,
                PredictedCategory = predicted,
                IsCorrect = string.Equals(
                    item.ExpectedCategory,
                    predicted,
                    StringComparison.OrdinalIgnoreCase)
            };
        }).ToList();

        var categories = cases
            .Select(item => item.ExpectedCategory)
            .Concat(results.Select(item => item.PredictedCategory))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var metrics = categories.Select(category =>
        {
            var truePositives = results.Count(item =>
                Matches(item.ExpectedCategory, category) &&
                Matches(item.PredictedCategory, category));

            var falsePositives = results.Count(item =>
                !Matches(item.ExpectedCategory, category) &&
                Matches(item.PredictedCategory, category));

            var falseNegatives = results.Count(item =>
                Matches(item.ExpectedCategory, category) &&
                !Matches(item.PredictedCategory, category));

            return new CategoryMetric
            {
                Category = category,
                TruePositives = truePositives,
                FalsePositives = falsePositives,
                FalseNegatives = falseNegatives,
                Precision = Divide(
                    truePositives,
                    truePositives + falsePositives),
                Recall = Divide(
                    truePositives,
                    truePositives + falseNegatives)
            };
        }).ToList();

        var correct = results.Count(item => item.IsCorrect);

        return new EvaluationReport
        {
            TotalCases = results.Count,
            CorrectPredictions = correct,
            Accuracy = (double)correct / results.Count,
            CategoryMetrics = metrics,
            Results = results
        };
    }

    private static bool Matches(string first, string second) =>
        string.Equals(
            first,
            second,
            StringComparison.OrdinalIgnoreCase);

    private static double Divide(int numerator, int denominator) =>
        denominator == 0 ? 0 : (double)numerator / denominator;
}
