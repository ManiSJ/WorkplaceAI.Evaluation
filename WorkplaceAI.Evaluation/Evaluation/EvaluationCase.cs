
namespace WorkplaceAI.Evaluation.Evaluation;

public sealed class EvaluationCase
{
    public int Id { get; set; }

    public string Enquiry { get; set; } = string.Empty;

    public string ExpectedCategory { get; set; } = string.Empty;
}
