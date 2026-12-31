using TreeSitter;
using Wright.AstTranslation.Translators;
using Wright.Entities.Features.Function;

namespace Wright.Tests.AstTranslation;

public class CTranslatorTest
{
    [Theory]
    [InlineData("void run(void) {}", "void")]
    [InlineData("int total(void) { return 0; }", "int")]
    [InlineData("const char* name(void) { return 0; }", "const char*")]
    public void TranslatePreservesReturnType(string source, string expected)
    {
        using Parser parser = new(new Language("C"));
        using var tree = parser.Parse(source);

        var entity = Assert.IsType<FunctionEntity>(new CTranslator().Translate(tree!.RootNode.FirstChild!));

        Assert.Equal(expected, entity.ReturnType);
    }
}
