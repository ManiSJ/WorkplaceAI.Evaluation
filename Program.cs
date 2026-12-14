using WorkplaceAI.Evaluation.Classification;

var builder = WebApplication.CreateBuilder(args);

var openApiKey = builder.Configuration["OpenAI:ApiKey"];

if (!string.IsNullOrWhiteSpace(openApiKey))
{
    builder.Services.AddSingleton(
        new ChatGptEnquiryClassifier(openApiKey));
}

var geminiApiKey = builder.Configuration["Gemini:ApiKey"];

if (!string.IsNullOrWhiteSpace(geminiApiKey))
{
    builder.Services.AddSingleton(
        new GeminiEnquiryClassifier(geminiApiKey));
}

// Add services to the container.
builder.Services.AddSingleton<
    WorkplaceAI.Evaluation.Classification.RulesBasedClassifier>();

builder.Services.AddSingleton<
    WorkplaceAI.Evaluation.Evaluation.EvaluationService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
