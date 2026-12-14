using Microsoft.AspNetCore.Mvc;
using WorkplaceAI.Evaluation.Classification;
using WorkplaceAI.Evaluation.Models;

namespace WorkplaceAI.Evaluation.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ClassificationController : ControllerBase
{
    private readonly RulesBasedClassifier _ruleBasedClassifier;
    private readonly ChatGptEnquiryClassifier? _chatGptClassifier;

    public ClassificationController(
        RulesBasedClassifier classifier,
        ChatGptEnquiryClassifier? chatGptClassifier = null)
    {
        _ruleBasedClassifier = classifier;
        _chatGptClassifier = chatGptClassifier;
    }

    [HttpPost]
    public IActionResult Classify(
        [FromBody] ClassifyRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Enquiry))
        {
            return BadRequest(new
            {
                error = "Enquiry must not be empty."
            });
        }

        var category = _ruleBasedClassifier.Classify(request.Enquiry);

        return Ok(new
        {
            enquiry = request.Enquiry,
            category
        });
    }

    [HttpPost("chatGpt")]
    public async Task<IActionResult> ClassifyWithLlm(
    [FromBody] ClassifyRequest request,
    CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Enquiry))
        {
            return BadRequest(new
            {
                error = "Enquiry must not be empty."
            });
        }

        if (_chatGptClassifier is null)
        {
            return StatusCode(503, new
            {
                error = "LLM is not configured. Add an API key first."
            });
        }

        var category = await _chatGptClassifier.ClassifyAsync(
            request.Enquiry,
            cancellationToken);

        return Ok(new
        {
            enquiry = request.Enquiry,
            category
        });
    }
}
