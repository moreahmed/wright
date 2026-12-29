using Wright.CodeAnatomy.DTOs;
using Wright.Entities;

namespace Wright.CodeAnatomy.Mappers;

public class EntityMapper
{
    public static FileSkeleton toFileSkeleton(Entity root)
    {
        return new FileSkeleton {
            Path = ""
        };
    }

    public static SignatureSkeleton toSignatureSkeleton(Entity entity)
    {
        return new SignatureSkeleton
        {
            Name = "",
            Type = "",
            Datatype = ""
        };
    }
}