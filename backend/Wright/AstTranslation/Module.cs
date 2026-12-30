using Wright.AstTranslation.Interfaces;
using Wright.AstTranslation.Factories;
using Wright.Shared.Interfaces;

namespace Wright.AstTranslation;

public class AstTranslationModule : IModule
{
    public void Register(IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddScoped<IAstTranslatorFactory<string>, LanguageAstTranslatorFactory>();
    }
}
