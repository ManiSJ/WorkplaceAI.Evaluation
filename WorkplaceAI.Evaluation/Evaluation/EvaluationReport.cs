
namespace WorkplaceAI.Evaluation.Evaluation;

public sealed class EvaluationReport
{
    public int TotalCases { get; set; }

    public int CorrectPredictions { get; set; }

    public double Accuracy { get; set; }

    public List<CategoryMetric> CategoryMetrics { get; set; } = [];

    public List<EvaluationResult> Results { get; set; } = [];
}

public sealed class CategoryMetric
{
    public string Category { get; set; } = string.Empty;

    public int TruePositives { get; set; }

    public int FalsePositives { get; set; }

    public int FalseNegatives { get; set; }

    public double Precision { get; set; }

    public double Recall { get; set; }
}

public sealed class EvaluationResult
{
    public int Id { get; set; }

    public string Enquiry { get; set; } = string.Empty;

    public string ExpectedCategory { get; set; } = string.Empty;

    public string PredictedCategory { get; set; } = string.Empty;

    public bool IsCorrect { get; set; }
}
