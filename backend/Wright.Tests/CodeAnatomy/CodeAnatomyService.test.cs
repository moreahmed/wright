using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Wright.AstTranslation;
using Wright.AstTranslation.Translators.Cpp;
using Wright.CodeAnatomy;

namespace Wright.Tests.CodeAnatomy;

public class CodeAnatomyServiceTest
{
    [Fact]
    public void ParseSourceCodeWithoutHttpContextThenReturnSkeleton()
    {
        using var provider = CreateProvider();
        using var scope = provider.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<ICodeAnatomyService>();

        var file = service.ParseSourceCode("class Example { int count; };", " cpp ");

        var signature = Assert.Single(file.Signatures);
        Assert.Equal("Example", signature.Name);
        var field = Assert.Single(signature.Internals);
        Assert.Equal("count", field.Name);
        Assert.Equal("int", field.Datatype);
    }

    [Theory]
    [InlineData("", "CPP", "Source code is required.")]
    [InlineData("class Example {};", "", "Language is required.")]
    [InlineData("class {", "CPP", "Source code contains syntax errors.")]
    public void ParseSourceCodeWhenInputInvalidThenThrowArgumentException(string code, string language, string message)
    {
        using var provider = CreateProvider();
        using var scope = provider.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<ICodeAnatomyService>();

        var error = Assert.Throws<ArgumentException>(() => service.ParseSourceCode(code, language));

        Assert.Equal(message, error.Message);
    }

    private static ServiceProvider CreateProvider()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();
        new AstTranslationModule().Register(services, configuration, null!);
        new CppTranslationModule().Register(services, configuration, null!);
        new CodeAnatomyModule().Register(services, configuration, null!);
        return services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true
        });
    }
}
