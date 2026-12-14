
namespace WorkplaceAI.Evaluation.Classification;

public interface IEnquiryClassifier
{
    Task<string> ClassifyAsync(
        string enquiry,
        CancellationToken cancellationToken = default);
}
