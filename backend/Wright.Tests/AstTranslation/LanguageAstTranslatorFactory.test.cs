using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Wright.AstTranslation;
using Wright.AstTranslation.Factories;
using Wright.AstTranslation.Grammer;
using Wright.AstTranslation.Interfaces;
using Wright.AstTranslation.Translators;
using Wright.AstTranslation.Translators.Cpp;
using Wright.Shared.Enums;

namespace Wright.Tests.AstTranslation;

public class LanguageAstTranslatorFactoryTest
{
    [Fact]
    public void CreateWhenCppModuleRegisteredThenResolveCppTranslatorAndDependencies()
    {
        var services = CreateServices();
        new CppTranslationModule().Register(services, new ConfigurationBuilder().Build(), null!);
        using var provider = BuildProvider(services);
        using var scope = provider.CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IAstTranslatorFactory<string>>();

        var translator = Assert.IsType<CppTranslator>(factory.Create("cpp"));

        Assert.Same(scope.ServiceProvider.GetRequiredService<CppTranslator>(), translator);
        Assert.Same(translator, factory.Create("CPP"));
        var nodeFactory = scope.ServiceProvider.GetRequiredService<CppNodeTranslatorFactory>();
        Assert.IsType<CppClassNodeTranslator>(nodeFactory.Create(IdentifierType.CLASS));
        var normalizer = scope.ServiceProvider.GetRequiredService<CppGrammerNormalizer>();
        Assert.Equal(IdentifierType.CLASS, normalizer.TryNormalize("class_specifier"));
        Assert.Equal(IdentifierType.CLASS, normalizer.TryNormalize("struct_specifier"));
        Assert.Equal(IdentifierType.FUNCTION, normalizer.TryNormalize("function_definition"));
    }

    [Fact]
    public void CreateWithoutCppModuleThenCppIsUnsupported()
    {
        using var provider = BuildProvider(CreateServices());
        using var scope = provider.CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IAstTranslatorFactory<string>>();

        Assert.Throws<KeyNotFoundException>(() => factory.Create("CPP"));
    }

    [Fact]
    public void CreateWhenAnotherLanguageRegisteredThenReturnMatchingDynamicTranslator()
    {
        var services = CreateServices();
        new CppTranslationModule().Register(services, new ConfigurationBuilder().Build(), null!);
        services.AddKeyedScoped<DynamicAstTranslator>("CUSTOM", (provider, _) =>
            new DynamicAstTranslator(provider.GetRequiredService<CppNodeTranslatorFactory>(),
                provider.GetRequiredService<CppGrammerNormalizer>()));
        using var provider = BuildProvider(services);
        using var scope = provider.CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IAstTranslatorFactory<string>>();

        var custom = factory.Create("custom");

        Assert.IsType<DynamicAstTranslator>(custom);
        Assert.Same(scope.ServiceProvider.GetRequiredKeyedService<DynamicAstTranslator>("CUSTOM"), custom);
        Assert.NotSame(factory.Create("CPP"), custom);
    }

    [Fact]
    public void CreateInSeparateScopesThenReturnSeparateTranslators()
    {
        var services = CreateServices();
        new CppTranslationModule().Register(services, new ConfigurationBuilder().Build(), null!);
        using var provider = BuildProvider(services);
        using var first = provider.CreateScope();
        using var second = provider.CreateScope();

        var firstTranslator = first.ServiceProvider.GetRequiredService<IAstTranslatorFactory<string>>().Create("CPP");
        var secondTranslator = second.ServiceProvider.GetRequiredService<IAstTranslatorFactory<string>>().Create("CPP");

        Assert.NotSame(firstTranslator, secondTranslator);
    }

    [Fact]
    public void CreateWhenUnsupportedThenThrowKeyNotFoundException()
    {
        using var provider = BuildProvider(CreateServices());
        using var scope = provider.CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IAstTranslatorFactory<string>>();

        var error = Assert.Throws<KeyNotFoundException>(() => factory.Create("unsupported"));

        Assert.Contains("unsupported", error.Message);
    }

    [Fact]
    public void CreateWhenNullThenThrowArgumentNullException()
    {
        using var provider = BuildProvider(CreateServices());
        using var scope = provider.CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IAstTranslatorFactory<string>>();

        Assert.Throws<ArgumentNullException>(() => factory.Create(null!));
    }

    private static ServiceCollection CreateServices()
    {
        var services = new ServiceCollection();
        new AstTranslationModule().Register(services, new ConfigurationBuilder().Build(), null!);
        return services;
    }

    private static ServiceProvider BuildProvider(IServiceCollection services) => services.BuildServiceProvider(
        new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
}
