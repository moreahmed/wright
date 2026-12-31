using Wright.Entities.Features.Function;

namespace Wright.Tests.Entities;

public class FunctionEntityTest
{
    [Theory]
    [InlineData("int", "double", true)]
    [InlineData(null, "void", true)]
    [InlineData("void", "void", false)]
    [InlineData(null, null, false)]
    public void CompareDetectsReturnTypeChanges(string? before, string? after, bool expected)
    {
        var original = new FunctionEntity { Name = "Run", ReturnType = before };
        var updated = new FunctionEntity { Name = "Run", ReturnType = after };

        var diff = original.Compare(updated);

        Assert.Equal(expected, diff.IsDifferent);
        Assert.NotNull(diff.Mismatches);
        if (expected) Assert.Contains("Return type mismatch", diff.Mismatches);
        else Assert.Empty(diff.Mismatches);
    }
}
