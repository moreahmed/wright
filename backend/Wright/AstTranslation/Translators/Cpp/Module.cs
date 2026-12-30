using Wright.AstTranslation.Grammer;
using Wright.Shared.Interfaces;

namespace Wright.AstTranslation.Translators.Cpp;

public class CppTranslationModule : IModule
{
    public void Register(IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddScoped<CppNodeTranslatorFactory>();
        services.AddScoped<CppGrammerNormalizer>();
        services.AddScoped<CppTranslator>();
        services.AddKeyedScoped<DynamicAstTranslator>("CPP",
            (provider, _) => provider.GetRequiredService<CppTranslator>());
    }
}
