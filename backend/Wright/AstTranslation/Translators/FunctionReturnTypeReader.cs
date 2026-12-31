using TreeSitter;

namespace Wright.AstTranslation.Translators;

internal static class FunctionReturnTypeReader
{
    public static string? Read(Node function)
    {
        Node? type = function.GetChildForField("type");
        if (type is null) return null; // Constructors and destructors have no return type.

        List<string> modifiers = [];
        Node? declarator = function.GetChildForField("declarator");
        while (declarator is not null && declarator.Type != "function_declarator")
        {
            Node? nested = declarator.GetChildForField("declarator") ?? declarator.NamedChildren.FirstOrDefault();
            if (nested is null) break;

            string text = declarator.Text ?? string.Empty;
            string nestedText = nested.Text ?? string.Empty;
            int offset = text.IndexOf(nestedText, StringComparison.Ordinal);
            if (offset > 0) modifiers.Add(text[..offset].Trim());
            declarator = nested;
        }

        Node? trailingReturn = declarator?.NamedChildren
            .FirstOrDefault(child => child.Type == "trailing_return_type");
        if (trailingReturn?.Text is string trailingText)
            return trailingText[2..].Trim();

        var typeParts = function.NamedChildren
            .Where(child => child.Type == "type_qualifier" ||
                (child.Type == type.Type && child.Text == type.Text))
            .Select(child => child.Text);
        return string.Join(" ", typeParts) + string.Concat(modifiers);
    }
}
