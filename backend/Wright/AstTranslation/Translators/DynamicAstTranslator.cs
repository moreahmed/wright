using TreeSitter;
using Wright.AstTranslation.Grammer;
using Wright.AstTranslation.Interfaces;
using Wright.Entities;
using Wright.Entities.Features.Application;
using Wright.Shared.Enums;

namespace Wright.AstTranslation.Translators;

public class DynamicAstTranslator : IAstTranslator
{
    private readonly IAstTranslatorFactory<IdentifierType> _translationFactory;
    private readonly IGrammerNormalizer _grammerNormalizer;

    public DynamicAstTranslator(
        IAstTranslatorFactory<IdentifierType> translationFactory,
        IGrammerNormalizer grammerNormalizer
        )
    {
        _translationFactory = translationFactory;
        _grammerNormalizer = grammerNormalizer;
    }

    public Entity? Translate(Node tree)
    {
        ArgumentNullException.ThrowIfNull(tree);

        var root = new ApplicationEntity { Name = string.Empty };
        Stack<(Node Node, Entity Parent)> nodes = new();
        nodes.Push((tree, root));

        while (nodes.Count > 0)
        {
            var (node, parent) = nodes.Pop();

            var nodeType = _grammerNormalizer.TryNormalize(node.Type);
            Entity? entity = null;
            if (nodeType is not null)
            {
                var translator = _translationFactory.Create((IdentifierType)nodeType);
                entity = translator?.Translate(node);
            }

            if (entity is not null)
            {
                parent.Children.Add(entity);
                entity.Parent = parent;
                entity.ParentId = parent.Id;
            }

            var childParent = entity ?? parent;

            foreach (var child in node.NamedChildren.Reverse())
            {
                nodes.Push((child, childParent));
            }
        }

        return root;
    }
}
