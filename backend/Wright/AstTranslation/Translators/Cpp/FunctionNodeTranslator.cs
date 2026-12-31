using TreeSitter;
using Wright.AstTranslation.Interfaces;
using Wright.Entities;
using Wright.Entities.Features.Function;

namespace Wright.AstTranslation.Translators.Cpp;

public class CppFunctionNodeTranslator : IAstTranslator
{
    public Entity Translate(Node tree)
    {
        ArgumentNullException.ThrowIfNull(tree);

        if (tree.Type != "function_definition")
        {
            throw new NotSupportedException(
                $"C++ node type '{tree.Type}' cannot be translated to a function entity.");
        }

        Node? declarator = tree.GetChildForField("declarator");
        while (declarator is not null && declarator.Type != "function_declarator")
        {
            declarator = declarator.GetChildForField("declarator") ?? declarator.NamedChildren.FirstOrDefault();
        }

        string? name = declarator?.GetChildForField("declarator")?.Text;
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidOperationException("A C++ function definition must have a named declarator.");
        }

        Node? parameters = declarator!.GetChildForField("parameters");
        return new FunctionEntity
        {
            Name = name,
            ReturnType = FunctionReturnTypeReader.Read(tree),
            Parameters = parameters?.NamedChildren
                .Where(parameter => parameter.Type is "parameter_declaration" or "optional_parameter_declaration")
                .Where(parameter => parameter.GetChildForField("declarator") is not null ||
                    parameter.GetChildForField("type")?.Text != "void")
                .Select(parameter => new FunctionParameter
                {
                    Name = GetParameterName(parameter.GetChildForField("declarator")),
                    Type = parameter.GetChildForField("type")?.Text ?? "Unknown",
                })
                .ToList() ?? [],
        };
    }

    private static string GetParameterName(Node? declarator)
    {
        if (declarator is null)
        {
            return string.Empty;
        }

        if (declarator.Type == "identifier")
        {
            return declarator.Text ?? string.Empty;
        }

        return GetParameterName(declarator.GetChildForField("declarator") ??
            declarator.NamedChildren.FirstOrDefault());
    }
}
