using Wright.CodeAnatomy.DTOs;
using Wright.Entities;
using Wright.Entities.Features.Application;
using Wright.Entities.Features.Class;
using Wright.Entities.Features.Function;
using Wright.Entities.Features.Relation;
using Wright.Shared.Enums;

namespace Wright.CodeAnatomy.Mappers;

public class EntityMapper
{
    public static FileSkeleton ToFileSkeleton(Entity root)
    {
        ArgumentNullException.ThrowIfNull(root);

        return new FileSkeleton
        {
            Path = root.Name,
            Signatures = root.Children.Select(child => MapSignature(child, [])).ToList()
        };
    }

    public static SignatureSkeleton ToSignatureSkeleton(Entity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var parentPath = new List<string>();
        for (var parent = entity.Parent; parent is not null; parent = parent.Parent)
        {
            if (parent is not ApplicationEntity)
                parentPath.Add(parent.Name);
        }
        parentPath.Reverse();

        return MapSignature(entity, parentPath);
    }

    private static SignatureSkeleton MapSignature(Entity entity, List<string> parentPath)
    {
        List<string> symbolPath = entity is ApplicationEntity
            ? [.. parentPath]
            : [.. parentPath, entity.Name];

        var type = entity switch
        {
            ApplicationEntity => IdentifierType.APP,
            ClassEntity => IdentifierType.CLASS,
            FunctionEntity => IdentifierType.FUNCTION,
            RelationEntity => IdentifierType.RELATION,
            _ => IdentifierType.UNKNOWN
        };

        var signature = new SignatureSkeleton
        {
            Name = entity.Name,
            Type = type.ToIdentifierTypeString(),
            // Entities do not currently store declaration or return types.
            Datatype = string.Empty,
            SymbolPath = symbolPath
        };

        if (entity is ClassEntity classEntity)
        {
            signature.Internals.AddRange(classEntity.Attributes.Select(attribute => new SignatureSkeleton
            {
                Name = attribute.Name,
                Type = "field",
                Datatype = attribute.Type,
                SymbolPath = [.. symbolPath, attribute.Name]
            }));
        }
        else if (entity is FunctionEntity functionEntity)
        {
            signature.Internals.AddRange(functionEntity.Parameters.Select(parameter => new SignatureSkeleton
            {
                Name = parameter.Name,
                Type = "parameter",
                Datatype = parameter.Type,
                SymbolPath = [.. symbolPath, parameter.Name]
            }));
        }

        signature.Internals.AddRange(entity.Children.Select(child => MapSignature(child, symbolPath)));
        return signature;
    }
}
