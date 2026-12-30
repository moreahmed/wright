using TreeSitter;
using Wright.AstTranslation.Interfaces;
using Wright.CodeAnatomy.DTOs;
using Wright.CodeAnatomy.Mappers;
using Wright.Entities.Features.Application;

namespace Wright.CodeAnatomy;

public class CodeAnatomyService : ICodeAnatomyService
{
    private readonly IAstTranslatorFactory<string> _translatorFactory;

    public CodeAnatomyService(IAstTranslatorFactory<string> translatorFactory)
    {
        _translatorFactory = translatorFactory;
    }

    public FileSkeleton ParseSourceCode(string sourceCode, string language)
    {
        if (string.IsNullOrWhiteSpace(language))
            throw new ArgumentException("Language is required.");

        language = language.Trim().ToUpperInvariant();
        var translator = _translatorFactory.Create(language);

        if (string.IsNullOrWhiteSpace(sourceCode))
            throw new ArgumentException("Source code is required.");

        using var grammar = new Language(language);
        using var parser = new Parser(grammar);
        using var tree = parser.Parse(sourceCode);
        if (tree is null)
            throw new InvalidOperationException("Unable to parse the source code.");

        if (tree.RootNode.HasError)
            throw new ArgumentException("Source code contains syntax errors.");

        var entity = translator.Translate(tree.RootNode);
        // Raw source has no file path; use an unnamed file container for the response.
        var root = entity as ApplicationEntity ?? new ApplicationEntity
        {
            Name = string.Empty,
            Children = entity is null ? [] : [entity]
        };

        return EntityMapper.ToFileSkeleton(root);
    }
}
