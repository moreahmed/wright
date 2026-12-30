using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Wright.AstTranslation;
using Wright.AstTranslation.Translators.Cpp;
using Wright.CodeAnatomy;
using Wright.CodeAnatomy.DTOs;

namespace Wright.Tests.CodeAnatomy;

public class CodeAnatomyControllerTest
{
    [Fact]
    public async Task ParseSourceCodeThenPassRawBodyAndLanguageToService()
    {
        const string code = "// UTF-8: café\nclass Example {};";
        var service = new StubCodeAnatomyService();
        using var body = new MemoryStream(Encoding.UTF8.GetBytes(code));
        var context = new DefaultHttpContext();
        context.Request.Body = body;
        var controller = new CodeAnatomyController(service)
        {
            ControllerContext = new ControllerContext { HttpContext = context }
        };

        var response = await controller.ParseSourceCode("cpp");

        Assert.Equal(code, service.SourceCode);
        Assert.Equal("cpp", service.Language);
        Assert.Same(service.Result, Assert.IsType<OkObjectResult>(response.Result).Value);
        Assert.True(body.CanRead);
    }

    [Fact]
    public async Task ParseSourceCodeWhenCppThenReturnClassAndFields()
    {
        var response = await Parse("class Example { int count; };", " cpp ");

        var file = Assert.IsType<FileSkeleton>(Assert.IsType<OkObjectResult>(response.Result).Value);
        Assert.Empty(file.Path);
        var signature = Assert.Single(file.Signatures);
        Assert.Equal("Example", signature.Name);
        Assert.Equal("class", signature.Type);
        Assert.Equal(new[] { "Example" }, signature.SymbolPath);
        var field = Assert.Single(signature.Internals);
        Assert.Equal("count", field.Name);
        Assert.Equal("int", field.Datatype);
    }

    [Fact]
    public async Task ParseSourceCodeWhenMultipleDeclarationsInsideNamespaceThenPreserveBoth()
    {
        var response = await Parse("namespace demo { class First {}; class Second {}; }", "CPP");

        var file = Assert.IsType<FileSkeleton>(Assert.IsType<OkObjectResult>(response.Result).Value);
        Assert.Collection(file.Signatures,
            first =>
            {
                Assert.Equal("First", first.Name);
                Assert.Equal(new[] { "First" }, first.SymbolPath);
            },
            second => Assert.Equal("Second", second.Name));
    }

    [Fact]
    public async Task ParseSourceCodeWhenNoDeclarationsThenReturnEmptySkeleton()
    {
        var response = await Parse("// No declarations", "CPP");

        var file = Assert.IsType<FileSkeleton>(Assert.IsType<OkObjectResult>(response.Result).Value);
        Assert.Empty(file.Signatures);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ParseSourceCodeWhenEmptyThenReturnBadRequest(string code)
    {
        var response = await Parse(code, "CPP");

        Assert.IsType<BadRequestObjectResult>(response.Result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("unsupported")]
    public async Task ParseSourceCodeWhenLanguageInvalidThenReturnBadRequest(string? language)
    {
        var response = await Parse("class Example {};", language!);

        Assert.IsType<BadRequestObjectResult>(response.Result);
    }

    [Fact]
    public async Task ParseSourceCodeWhenSyntaxInvalidThenReturnBadRequest()
    {
        var response = await Parse("class {", "CPP");

        Assert.IsType<BadRequestObjectResult>(response.Result);
    }

    private static async Task<ActionResult<FileSkeleton>> Parse(string code, string language)
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();
        new AstTranslationModule().Register(services, configuration, null!);
        new CppTranslationModule().Register(services, configuration, null!);
        new CodeAnatomyModule().Register(services, configuration, null!);
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        using var body = new MemoryStream(Encoding.UTF8.GetBytes(code));
        var context = new DefaultHttpContext();
        context.Request.Body = body;
        var controller = new CodeAnatomyController(
            scope.ServiceProvider.GetRequiredService<ICodeAnatomyService>())
        {
            ControllerContext = new ControllerContext { HttpContext = context }
        };

        var response = await controller.ParseSourceCode(language);

        Assert.True(body.CanRead);
        return response;
    }

    private sealed class StubCodeAnatomyService : ICodeAnatomyService
    {
        public string? SourceCode { get; private set; }
        public string? Language { get; private set; }
        public FileSkeleton Result { get; } = new() { Path = string.Empty };

        public FileSkeleton ParseSourceCode(string sourceCode, string language)
        {
            SourceCode = sourceCode;
            Language = language;
            return Result;
        }
    }
}
