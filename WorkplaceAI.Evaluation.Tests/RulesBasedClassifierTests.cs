
using WorkplaceAI.Evaluation.Classification;
using Xunit;

namespace WorkplaceAI.Evaluation.Tests;

public sealed class RulesBasedClassifierTests
{
    private readonly RulesBasedClassifier _ruleBasedClassifier = new();

    [Theory]
    [InlineData("My employer has not paid my overtime", "Pay")]
    [InlineData("What is my annual leave balance?", "Leave")]
    [InlineData("I was unfairly dismissed", "Dismissal")]
    [InlineData("My roster keeps changing", "WorkingHours")]
    [InlineData("I need advice about workplace bullying", "Other")]
    public void Classify_ReturnsExpectedCategory(
        string enquiry,
        string expectedCategory)
    {
        // Act
        var result = _ruleBasedClassifier.Classify(enquiry);

        // Assert
        Assert.Equal(expectedCategory, result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Classify_EmptyEnquiry_ReturnsUnknown(
        string enquiry)
    {
        var result = _ruleBasedClassifier.Classify(enquiry);

        Assert.Equal("Unknown", result);
    }

    [Fact]
    public void Classify_NullEnquiry_ReturnsUnknown()
    {
        var result = _ruleBasedClassifier.Classify(null!);

        Assert.Equal("Unknown", result);
    }
}
