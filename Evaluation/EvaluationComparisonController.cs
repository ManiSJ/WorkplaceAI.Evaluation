using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using WorkplaceAI.Evaluation.Classification;

namespace WorkplaceAI.Evaluation.Evaluation;

[ApiController]
[Route("api/[controller]")]
public sealed class EvaluationComparisonController : ControllerBase
{
    private readonly RulesBasedClassifier _rulesClassifier;
    private readonly ChatGptEnquiryClassifier? _chatGptClassifier;
    private readonly GeminiEnquiryClassifier? _geminiClassifier;

    public EvaluationComparisonController(
        RulesBasedClassifier rulesClassifier,
        ChatGptEnquiryClassifier? chatGptClassifier = null,
        GeminiEnquiryClassifier? geminiClassifier = null)
    {
        _rulesClassifier = rulesClassifier;
        _chatGptClassifier = chatGptClassifier;
        _geminiClassifier = geminiClassifier;
    }

    [HttpGet("ChatGPTcompare")]
    public async Task<IActionResult> ChatGPTcompare(
        CancellationToken cancellationToken)
    {
        if (_chatGptClassifier is null)
        {
            return StatusCode(503, new
            {
                error = "LLM is not configured."
            });
        }

        var datasetPath = Path.Combine(
            AppContext.BaseDirectory,
            "Evaluation",
            "evaluation-dataset.json");

        if (!System.IO.File.Exists(datasetPath))
        {
            return StatusCode(500, new
            {
                error = "Evaluation dataset was not found."
            });
        }

        var json = await System.IO.File.ReadAllTextAsync(
            datasetPath, cancellationToken);

        var cases = JsonSerializer.Deserialize<EvaluationCase[]>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (cases is null || cases.Length == 0)
        {
            return StatusCode(500, new
            {
                error = "Evaluation dataset is empty or invalid."
            });
        }

        var results = new System.Collections.Generic.List<object>();

        int rulesCorrect = 0;
        int llmCorrect = 0;

        foreach (var item in cases)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var rulesPrediction = await _rulesClassifier.ClassifyAsync(
                item.Enquiry, cancellationToken);

            var llmPrediction = await _chatGptClassifier.ClassifyAsync(
                item.Enquiry, cancellationToken);

            bool rulesMatch = string.Equals(
                item.ExpectedCategory,
                rulesPrediction,
                StringComparison.OrdinalIgnoreCase);

            bool llmMatch = string.Equals(
                item.ExpectedCategory,
                llmPrediction,
                StringComparison.OrdinalIgnoreCase);

            if (rulesMatch) rulesCorrect++;
            if (llmMatch) llmCorrect++;

            results.Add(new
            {
                item.Id,
                item.Enquiry,
                expected = item.ExpectedCategory,
                rulesPrediction,
                rulesCorrect = rulesMatch,
                llmPrediction,
                llmCorrect = llmMatch
            });
        }

        return Ok(new
        {
            totalCases = cases.Length,
            rulesAccuracy = Math.Round(
                (double)rulesCorrect / cases.Length, 4),
            llmAccuracy = Math.Round(
                (double)llmCorrect / cases.Length, 4),
            rulesCorrect,
            llmCorrect,
            results
        });
    }

    [HttpGet("GeminiCompare")]
    public async Task<IActionResult> GeminiCompare(
        CancellationToken cancellationToken)
    {
        //if (_geminiClassifier is null)
        //{
        //    return StatusCode(503, new
        //    {
        //        error = "LLM is not configured."
        //    });
        //}

        //var datasetPath = Path.Combine(
        //    AppContext.BaseDirectory,
        //    "Evaluation",
        //    "evaluation-dataset.json");

        //if (!System.IO.File.Exists(datasetPath))
        //{
        //    return StatusCode(500, new
        //    {
        //        error = "Evaluation dataset was not found."
        //    });
        //}

        //var json = await System.IO.File.ReadAllTextAsync(
        //    datasetPath, cancellationToken);

        //var cases = JsonSerializer.Deserialize<EvaluationCase[]>(
        //    json,
        //    new JsonSerializerOptions
        //    {
        //        PropertyNameCaseInsensitive = true
        //    });

        //if (cases is null || cases.Length == 0)
        //{
        //    return StatusCode(500, new
        //    {
        //        error = "Evaluation dataset is empty or invalid."
        //    });
        //}

        //var dashboardResults = new List<ClassifierComparisonResult>();
        //var results = new System.Collections.Generic.List<object>();

        //int rulesCorrect = 0;
        //int llmCorrect = 0;

        //foreach (var item in cases)
        //{
        //    cancellationToken.ThrowIfCancellationRequested();

        //    var rulesPrediction = await _rulesClassifier.ClassifyAsync(
        //        item.Enquiry, cancellationToken);

        //    var llmPrediction = await _geminiClassifier.ClassifyAsync(
        //        item.Enquiry, cancellationToken);

        //    await Task.Delay(
        //           TimeSpan.FromSeconds(5),
        //           cancellationToken);

        //    bool rulesMatch = string.Equals(
        //        item.ExpectedCategory,
        //        rulesPrediction,
        //        StringComparison.OrdinalIgnoreCase);

        //    bool llmMatch = string.Equals(
        //        item.ExpectedCategory,
        //        llmPrediction,
        //        StringComparison.OrdinalIgnoreCase);

        //    if (rulesMatch) rulesCorrect++;
        //    if (llmMatch) llmCorrect++;

        //    results.Add(new
        //    {
        //        item.Id,
        //        item.Enquiry,
        //        expected = item.ExpectedCategory,
        //        rulesPrediction,
        //        rulesCorrect = rulesMatch,
        //        llmPrediction,
        //        llmCorrect = llmMatch
        //    });

        //    dashboardResults.Add(new ClassifierComparisonResult
        //    {
        //        Id = item.Id,
        //        Enquiry = item.Enquiry,
        //        Expected = item.ExpectedCategory,
        //        RulesPrediction = rulesPrediction,
        //        RulesCorrect = rulesMatch,
        //        LlmPrediction = llmPrediction,
        //        LlmCorrect = llmMatch
        //    });
        //}

        //var dashboardReport = new ClassifierComparisonReport
        //{
        //    TotalCases = cases.Length,
        //    RulesCorrect = rulesCorrect,
        //    LlmCorrect = llmCorrect,
        //    RulesAccuracy = Math.Round(
        //        (double)rulesCorrect / cases.Length, 4),
        //    LlmAccuracy = Math.Round(
        //        (double)llmCorrect / cases.Length, 4),
        //    Results = dashboardResults
        //};
        //GenerateResultJson(dashboardReport);
        //GenerateHtmlDashboard();

        //return Ok(new
        //{
        //    totalCases = cases.Length,
        //    rulesAccuracy = Math.Round(
        //        (double)rulesCorrect / cases.Length, 4),
        //    llmAccuracy = Math.Round(
        //        (double)llmCorrect / cases.Length, 4),
        //    rulesCorrect,
        //    llmCorrect,
        //    results
        //});

        GenerateHtmlDashboard();

        return Ok();
    }

    private void GenerateResultJson(ClassifierComparisonReport report)
    {
        var jsonPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "evaluation-results.json");

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var resultJson = JsonSerializer.Serialize(report, options);

        System.IO.File.WriteAllText(jsonPath, resultJson);
    }

    private void GenerateHtmlDashboard()
    {
        var jsonPath = Path.Combine(
        Directory.GetCurrentDirectory(),
        "evaluation-results.json"); 
        
        var htmlPath = Path.Combine(
          Directory.GetCurrentDirectory(),
          "evaluation-report.html");

        var generator = new EvaluationReportGenerator();

        generator.Generate(jsonPath, htmlPath);
    }
}
