using Wright.AstTranslation.Interfaces;
using Wright.AstTranslation.Translators;

namespace Wright.AstTranslation.Factories;

public class LanguageAstTranslatorFactory : IAstTranslatorFactory<string>
{
    private readonly IServiceProvider _services;

    public LanguageAstTranslatorFactory(IServiceProvider services)
    {
        _services = services;
    }

    public IAstTranslator Create(string language)
    {
        ArgumentNullException.ThrowIfNull(language);

        return _services.GetKeyedService<DynamicAstTranslator>(language.ToUpperInvariant())
            ?? throw new KeyNotFoundException($"Language '{language}' is not supported");
    }
}
