using TreeSitter;
using Wright.AstTranslation.Translators.Cpp;
using Wright.Entities.Features.Function;

namespace Wright.Tests.AstTranslation.Cpp;

public class CppFunctionNodeTranslatorTest
{
    [Theory]
    [InlineData("void run() {}", "void")]
    [InlineData("int total() { return 0; }", "int")]
    [InlineData("const char* name() { return nullptr; }", "const char*")]
    [InlineData("int& value() { static int n; return n; }", "int&")]
    [InlineData("auto total() -> double { return 0; }", "double")]
    [InlineData("Example::Example() {}", null)]
    [InlineData("Example::~Example() {}", null)]
    public void TranslatePreservesReturnType(string source, string? returnType)
    {
        using Parser parser = new(new Language("CPP"));
        using var tree = parser.Parse(source);

        var entity = Assert.IsType<FunctionEntity>(
            new CppFunctionNodeTranslator().Translate(tree!.RootNode.FirstChild!));

        Assert.Equal(returnType, entity.ReturnType);
    }

    [Theory]
    [InlineData("void example() {}", "example")]
    [InlineData("void example(void) {}", "example")]
    [InlineData("int* example() { return nullptr; }", "example")]
    [InlineData("void Example::run() {}", "Example::run")]
    public void TranslateFunctionWithoutParametersReturnsNamedFunctionEntity(string source, string name)
    {
        using Parser parser = new(new Language("CPP"));
        using var tree = parser.Parse(source);

        var entity = Assert.IsType<FunctionEntity>(
            new CppFunctionNodeTranslator().Translate(tree!.RootNode.FirstChild!));

        Assert.Equal(name, entity.Name);
        Assert.Empty(entity.Parameters);
    }

    [Fact]
    public void TranslateFunctionReturnsParametersInDeclarationOrder()
    {
        using Parser parser = new(new Language("CPP"));
        using var tree = parser.Parse("double calculate(int count, double scale = 1.0) { return count * scale; }");

        var entity = Assert.IsType<FunctionEntity>(
            new CppFunctionNodeTranslator().Translate(tree!.RootNode.FirstChild!));

        Assert.Equal("calculate", entity.Name);
        Assert.Collection(entity.Parameters,
            parameter =>
            {
                Assert.Equal("count", parameter.Name);
                Assert.Equal("int", parameter.Type);
            },
            parameter =>
            {
                Assert.Equal("scale", parameter.Name);
                Assert.Equal("double", parameter.Type);
            });
    }

    [Theory]
    [InlineData("void process(int* value) {}", "value")]
    [InlineData("void process(int& value) {}", "value")]
    [InlineData("void process(int values[]) {}", "values")]
    [InlineData("void process(int) {}", "")]
    public void TranslateParameterExtractsNameFromDeclarator(string source, string name)
    {
        using Parser parser = new(new Language("CPP"));
        using var tree = parser.Parse(source);

        var entity = Assert.IsType<FunctionEntity>(
            new CppFunctionNodeTranslator().Translate(tree!.RootNode.FirstChild!));

        var parameter = Assert.Single(entity.Parameters);
        Assert.Equal(name, parameter.Name);
        Assert.Equal("int", parameter.Type);
    }

    [Fact]
    public void TranslateNonFunctionNodeThrowsNotSupportedException()
    {
        using Parser parser = new(new Language("CPP"));
        using var tree = parser.Parse("class Example {};");

        Assert.Throws<NotSupportedException>(() =>
            new CppFunctionNodeTranslator().Translate(tree!.RootNode.FirstChild!));
    }

    [Fact]
    public void TranslateNullThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new CppFunctionNodeTranslator().Translate(null!));
    }
}
