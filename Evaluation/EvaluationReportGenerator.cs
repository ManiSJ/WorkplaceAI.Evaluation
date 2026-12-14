using System.Text.Json;

namespace WorkplaceAI.Evaluation;

public class EvaluationReportGenerator
{
    public void Generate(string jsonFilePath, string htmlFilePath)
    {
        // 1. Read the evaluation JSON file.
        var json = File.ReadAllText(jsonFilePath);

        // 2. Convert JSON into C# objects.
        var report = JsonSerializer.Deserialize<ClassifierComparisonReport>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (report == null)
        {
            throw new InvalidOperationException(
                "Could not read the evaluation results.");
        }

        // 3. Convert the report object back to JSON for JavaScript.
        var reportJson = JsonSerializer.Serialize(report,
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

        // 4. Generate the HTML dashboard.
        var html = BuildHtml(reportJson);

        // 5. Save the HTML report.
        File.WriteAllText(htmlFilePath, html);
    }

    private static string BuildHtml(string reportJson)
    {
        return """
        <!DOCTYPE html>
        <html lang="en">
        <head>
            <meta charset="UTF-8">
            <meta name="viewport"
                  content="width=device-width, initial-scale=1.0">

            <title>WorkplaceAI - Classifier Evaluation</title>

            <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>

            <style>
                body {
                    font-family: Arial, sans-serif;
                    background: #f4f6f9;
                    color: #1f2937;
                    margin: 0;
                    padding: 30px;
                }

                .container {
                    max-width: 1100px;
                    margin: auto;
                }

                .cards {
                    display: grid;
                    grid-template-columns:
                        repeat(auto-fit, minmax(210px, 1fr));
                    gap: 18px;
                    margin: 25px 0;
                }

                .card, .panel {
                    background: white;
                    padding: 22px;
                    border-radius: 12px;
                    box-shadow: 0 2px 8px #0000000d;
                }

                .metric {
                    font-size: 32px;
                    font-weight: bold;
                    margin: 12px 0;
                }

                .charts {
                    display: grid;
                    grid-template-columns:
                        repeat(auto-fit, minmax(300px, 1fr));
                    gap: 18px;
                }

                .chart-container {
                    height: 280px;
                }

                table {
                    width: 100%;
                    border-collapse: collapse;
                    background: white;
                    margin-top: 20px;
                }

                th, td {
                    padding: 12px;
                    border-bottom: 1px solid #e5e7eb;
                    text-align: left;
                }

                th {
                    background: #e9eef5;
                }

                .table-wrapper {
                    overflow-x: auto;
                }

                .correct { color: #15803d; }
                .incorrect { color: #b91c1c; }

                .note {
                    color: #64748b;
                    margin-top: 25px;
                }
            </style>
        </head>

        <body>
        <main class="container">
            <h1>WORKPLACEAI</h1>
            <h2>Classifier Evaluation</h2>
            <p>Test dataset performance</p>

            <section class="cards">
                <div class="card">
                    <h3>Rules accuracy</h3>
                    <div class="metric" id="rulesAccuracy"></div>
                    <p id="rulesCorrect"></p>
                </div>

                <div class="card">
                    <h3>LLM accuracy</h3>
                    <div class="metric" id="llmAccuracy"></div>
                    <p id="llmCorrect"></p>
                </div>

                <div class="card">
                    <h3>Additional correct cases</h3>
                    <div class="metric" id="additionalCorrect"></div>
                </div>

                <div class="card">
                    <h3>Accuracy improvement</h3>
                    <div class="metric" id="accuracyImprovement"></div>
                    <p>Percentage points</p>
                </div>
            </section>

            <section class="charts">
                <div class="panel">
                    <h3>Accuracy comparison</h3>
                    <div class="chart-container">
                        <canvas id="accuracyChart"></canvas>
                    </div>
                </div>

                <div class="panel">
                    <h3>Rules: correct vs incorrect</h3>
                    <div class="chart-container">
                        <canvas id="rulesChart"></canvas>
                    </div>
                </div>

                <div class="panel">
                    <h3>LLM: correct vs incorrect</h3>
                    <div class="chart-container">
                        <canvas id="llmChart"></canvas>
                    </div>
                </div>
            </section>

            <h2>Individual test results</h2>
            <div class="table-wrapper">
                <table>
                    <thead>
                        <tr>
                            <th>ID</th>
                            <th>Enquiry</th>
                            <th>Expected</th>
                            <th>Rules prediction</th>
                            <th>LLM prediction</th>
                        </tr>
                    </thead>
                    <tbody id="resultsBody"></tbody>
                </table>
            </div>

            <p class="note">
                Results describe this test dataset and do not guarantee
                future classification performance.
            </p>
        </main>

        <script>
            const report = __REPORT_JSON__;

            const total = report.totalCases;
            const rulesCorrect = report.rulesCorrect;
            const llmCorrect = report.llmCorrect;

            const rulesAccuracy =
                total ? rulesCorrect / total * 100 : 0;
            const llmAccuracy =
                total ? llmCorrect / total * 100 : 0;

            document.getElementById("rulesAccuracy").textContent =
                rulesAccuracy.toFixed(0) + "%";

            document.getElementById("llmAccuracy").textContent =
                llmAccuracy.toFixed(0) + "%";

            document.getElementById("rulesCorrect").textContent =
                rulesCorrect + " of " + total + " correct";

            document.getElementById("llmCorrect").textContent =
                llmCorrect + " of " + total + " correct";

            document.getElementById("additionalCorrect").textContent =
                "+" + (llmCorrect - rulesCorrect);

            document.getElementById("accuracyImprovement").textContent =
                (llmAccuracy - rulesAccuracy).toFixed(0) + " pp";

            new Chart(document.getElementById("accuracyChart"), {
                type: "bar",
                data: {
                    labels: ["Rules", "LLM"],
                    datasets: [{
                        label: "Accuracy (%)",
                        data: [rulesAccuracy, llmAccuracy],
                        backgroundColor: ["#64748b", "#16a34a"]
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    scales: {
                        y: {
                            min: 0,
                            max: 100,
                            ticks: {
                                callback: value => value + "%"
                            }
                        }
                    }
                }
            });

            function createPieChart(elementId, correct, total) {
                new Chart(document.getElementById(elementId), {
                    type: "pie",
                    data: {
                        labels: ["Correct", "Incorrect"],
                        datasets: [{
                            data: [correct, total - correct],
                            backgroundColor: ["#16a34a", "#dc2626"]
                        }]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: false
                    }
                });
            }

            createPieChart("rulesChart", rulesCorrect, total);
            createPieChart("llmChart", llmCorrect, total);

            const body = document.getElementById("resultsBody");

            for (const item of report.results) {
                const row = document.createElement("tr");

                const values = [
                    item.id,
                    item.enquiry,
                    item.expected,
                    item.rulesPrediction,
                    item.llmPrediction
                ];

                for (let i = 0; i < values.length; i++) {
                    const cell = document.createElement("td");
                    cell.textContent = values[i] ?? "";

                    if (i === 3) {
                        cell.className =
                            item.rulesCorrect ? "correct" : "incorrect";
                    }

                    if (i === 4) {
                        cell.className =
                            item.llmCorrect ? "correct" : "incorrect";
                    }

                    row.appendChild(cell);
                }

                body.appendChild(row);
            }
        </script>
        </body>
        </html>
        """.Replace("__REPORT_JSON__", reportJson);
    }
}

public class ClassifierComparisonReport
{
    public int TotalCases { get; set; }
    public double RulesAccuracy { get; set; }
    public double LlmAccuracy { get; set; }
    public int RulesCorrect { get; set; }
    public int LlmCorrect { get; set; }
    public List<ClassifierComparisonResult> Results { get; set; } = [];
}

public class ClassifierComparisonResult
{
    public int Id { get; set; }
    public string Enquiry { get; set; } = "";
    public string Expected { get; set; } = "";
    public string RulesPrediction { get; set; } = "";
    public bool RulesCorrect { get; set; }
    public string LlmPrediction { get; set; } = "";
    public bool LlmCorrect { get; set; }
}
