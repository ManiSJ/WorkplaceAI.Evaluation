using Microsoft.AspNetCore.Mvc;
using WorkplaceAI.Evaluation.Evaluation;

namespace WorkplaceAI.Evaluation.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class EvaluationController : ControllerBase
{
    private readonly EvaluationService _evaluationService;

    public EvaluationController(EvaluationService evaluationService)
    {
        _evaluationService = evaluationService;
    }

    [HttpGet]
    public async Task<ActionResult<EvaluationReport>> Evaluate(
        CancellationToken cancellationToken)
    {
        var report = await _evaluationService.EvaluateAsync(
            cancellationToken);

        return Ok(report);
    }
}
