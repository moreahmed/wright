using Wright.CodeAnatomy.DTOs;

namespace Wright.CodeAnatomy;

public interface ICodeAnatomyService
{
    FileSkeleton ParseSourceCode(string sourceCode, string language);
}
