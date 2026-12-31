using Wright.CodeAnatomy.Mappers;
using Wright.Entities;
using Wright.Entities.Features.Application;
using Wright.Entities.Features.Class;
using Wright.Entities.Features.Function;
using Wright.Entities.Features.Relation;

namespace Wright.Tests.CodeAnatomy;

public class EntityMapperTest
{
    [Theory]
    [InlineData("Money", "Money")]
    [InlineData("void", "void")]
    [InlineData(null, "")]
    public void ToSignatureSkeletonMapsFunctionReturnTypeToDatatype(string? returnType, string expected)
    {
        var entity = new FunctionEntity { Name = "Calculate", ReturnType = returnType };

        Assert.Equal(expected, EntityMapper.ToSignatureSkeleton(entity).Datatype);
    }

    [Fact]
    public void ToFileSkeletonWhenNestedThenPreserveHierarchyWithoutParentLinks()
    {
        var method = new FunctionEntity { Name = "Run" };
        var root = new ApplicationEntity
        {
            Name = "src/Worker.cs",
            Children =
            [
                new ClassEntity { Name = "Worker", Children = [method] },
                new FunctionEntity { Name = "Main" }
            ]
        };

        var result = EntityMapper.ToFileSkeleton(root);

        Assert.Equal("src/Worker.cs", result.Path);
        Assert.Collection(result.Signatures,
            worker =>
            {
                Assert.Equal("Worker", worker.Name);
                Assert.Equal("class", worker.Type);
                Assert.Equal(new[] { "Worker" }, worker.SymbolPath);
                var run = Assert.Single(worker.Internals);
                Assert.Equal("Run", run.Name);
                Assert.Equal("function", run.Type);
                Assert.Equal(new[] { "Worker", "Run" }, run.SymbolPath);
            },
            main =>
            {
                Assert.Equal("Main", main.Name);
                Assert.Equal(new[] { "Main" }, main.SymbolPath);
            });
        Assert.Null(method.Parent);
    }

    [Fact]
    public void ToFileSkeletonWhenEmptyThenReturnPathWithoutSignatures()
    {
        var result = EntityMapper.ToFileSkeleton(new ApplicationEntity { Name = "empty.cs" });

        Assert.Equal("empty.cs", result.Path);
        Assert.Empty(result.Signatures);
    }

    [Fact]
    public void ToSignatureSkeletonWhenClassHasFieldsAndMethodsThenMapBoth()
    {
        var entity = new ClassEntity
        {
            Name = "Worker",
            Attributes = [new AttributeField { Name = "count", Type = "int" }],
            Children = [new FunctionEntity { Name = "Run" }]
        };

        var result = EntityMapper.ToSignatureSkeleton(entity);

        Assert.Collection(result.Internals,
            field =>
            {
                Assert.Equal("count", field.Name);
                Assert.Equal("field", field.Type);
                Assert.Equal("int", field.Datatype);
                Assert.Equal(new[] { "Worker", "count" }, field.SymbolPath);
                Assert.Empty(field.Internals);
                Assert.False(field.CanReadCode);
            },
            method => Assert.Equal("Run", method.Name));
        Assert.Empty(result.Datatype);
        Assert.Empty(result.Modifiers);
        Assert.False(result.CanReadCode);
    }

    [Fact]
    public void ToSignatureSkeletonWhenFunctionHasParametersAndChildrenThenMapBoth()
    {
        var entity = new FunctionEntity
        {
            Name = "Run",
            Parameters =
            [
                new FunctionParameter { Name = "count", Type = "int" },
                new FunctionParameter { Name = "name", Type = "string" }
            ],
            Children = [new FunctionEntity { Name = "Helper" }]
        };

        var result = EntityMapper.ToSignatureSkeleton(entity);

        Assert.Collection(result.Internals,
            count =>
            {
                Assert.Equal("count", count.Name);
                Assert.Equal("parameter", count.Type);
                Assert.Equal("int", count.Datatype);
                Assert.Equal(new[] { "Run", "count" }, count.SymbolPath);
            },
            name =>
            {
                Assert.Equal("name", name.Name);
                Assert.Equal("parameter", name.Type);
                Assert.Equal("string", name.Datatype);
                Assert.Equal(new[] { "Run", "name" }, name.SymbolPath);
            },
            helper =>
            {
                Assert.Equal("Helper", helper.Name);
                Assert.Equal("function", helper.Type);
                Assert.Equal(new[] { "Run", "Helper" }, helper.SymbolPath);
            });
    }

    [Fact]
    public void ToSignatureSkeletonWhenParentLinksExistThenBuildPathInAncestorOrder()
    {
        var app = new ApplicationEntity { Name = "app" };
        var outer = new ClassEntity { Name = "Outer", Parent = app };
        var inner = new ClassEntity { Name = "Inner", Parent = outer };
        var method = new FunctionEntity { Name = "Run", Parent = inner };

        var result = EntityMapper.ToSignatureSkeleton(method);

        Assert.Equal(new[] { "Outer", "Inner", "Run" }, result.SymbolPath);
    }

    [Fact]
    public void ToSignatureSkeletonWhenApplicationThenExcludeApplicationFromPaths()
    {
        var app = new ApplicationEntity
        {
            Name = "app",
            Children = [new ClassEntity { Name = "Worker" }]
        };

        var result = EntityMapper.ToSignatureSkeleton(app);

        Assert.Equal("app", result.Name);
        Assert.Equal("app", result.Type);
        Assert.Empty(result.SymbolPath);
        Assert.Equal(new[] { "Worker" }, Assert.Single(result.Internals).SymbolPath);
    }

    [Fact]
    public void ToSignatureSkeletonWhenRelationThenDoNotTraverseSourceOrTarget()
    {
        var function = new FunctionEntity { Name = "Run" };
        var relation = new RelationEntity
        {
            Name = "Run->Run",
            Source = function,
            Target = function,
            Parent = function
        };
        function.Children.Add(relation);

        var result = EntityMapper.ToSignatureSkeleton(function);

        var child = Assert.Single(result.Internals);
        Assert.Equal("Run->Run", child.Name);
        Assert.Equal("relation", child.Type);
        Assert.Empty(child.Internals);
    }

    [Fact]
    public void ToSignatureSkeletonWhenUnknownEntityThenPreserveNameAndChildren()
    {
        var entity = new UnknownEntity
        {
            Name = "custom",
            Children = [new ClassEntity { Name = "Worker" }]
        };

        var result = EntityMapper.ToSignatureSkeleton(entity);

        Assert.Equal("custom", result.Name);
        Assert.Equal("unknown", result.Type);
        Assert.Equal(new[] { "custom", "Worker" }, Assert.Single(result.Internals).SymbolPath);
    }

    [Fact]
    public void ToFileSkeletonWhenNullThenThrowArgumentNullException()
    {
        var error = Assert.Throws<ArgumentNullException>(() => EntityMapper.ToFileSkeleton(null!));

        Assert.Equal("root", error.ParamName);
    }

    [Fact]
    public void ToSignatureSkeletonWhenNullThenThrowArgumentNullException()
    {
        var error = Assert.Throws<ArgumentNullException>(() => EntityMapper.ToSignatureSkeleton(null!));

        Assert.Equal("entity", error.ParamName);
    }

    private sealed class UnknownEntity : Entity
    {
        public override EntityDiff Compare(Entity other) => new() { IsDifferent = false };
    }
}
