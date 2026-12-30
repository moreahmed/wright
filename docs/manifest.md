# Wright backend documentation

This directory documents the current backend in `backend/Wright`. The OpenAPI specification is [endpoints/core.yml](endpoints/core.yml); open it in a Swagger-compatible viewer. JSON Schema files use draft 2020-12 and camelCase property names, matching ASP.NET Core's default JSON naming policy.

## Entity models

| C# model | Schema | Properties added to Entity |
| --- | --- | --- |
| Entity (abstract) | [entity.json](schemas/entities/entity.json) | `id`, `name`, `parentId`, `parent`, `children` |
| ApplicationEntity | [application.json](schemas/entities/application.json) | None |
| ClassEntity | [class.json](schemas/entities/class.json) | `attributes`: AttributeField array |
| FunctionEntity | [function.json](schemas/entities/function.json) | `parameters`: FunctionParameter array |
| RelationEntity | [relation.json](schemas/entities/relation.json) | `targetId`, `sourceId`, `target`, `source`, `type` |

`Entity.Name` is required. IDs are GUIDs generated at construction; parent references are nullable and children default to an empty list. The model has no type discriminator. Parent/child and source/target navigation can form cycles, so these model schemas do not imply that entity graphs can be returned directly as JSON. The parse endpoint returns DTOs instead.

[AttributeField](schemas/entities/field.json) and [FunctionParameter](schemas/entities/parameter.json) are value objects with required `name` and `type` strings. They are not entities and have no IDs. `RelationTypes` currently contains only `Uses = 0`, serialized numerically. A relation's `type` is different from the string `type` in a signature DTO.

Methods belong in `Entity.Children` as FunctionEntity objects; class fields belong in `ClassEntity.Attributes`. The models do not store modifiers, return types, constructors, inheritance, component membership, or default field values. `Compare` methods return EntityDiff (`isDifferent`, `mismatches`); comparison is not exposed as an HTTP endpoint.

The old [component.json](schemas/entities/component.json) and [method.json](schemas/entities/method.json) paths are deprecated aliases to ApplicationEntity and FunctionEntity. There is no ComponentEntity or MethodEntity model.

## HTTP endpoints

The HTTP launch profile uses `http://localhost:5160`; HTTPS uses `https://localhost:7240`. There is no shared `/api` prefix for controller routes.

| Method | Route | Behavior |
| --- | --- | --- |
| POST | `/anatomy/file/parse?language=CPP` | Parse UTF-8 raw source and return FileSkeleton |
| GET | `/health` | Return plain text `Wright is healthy` |
| GET | `/api/dev/github/{installationId}` | Create and return a GitHub installation token using configured app credentials |

The GitHub development helper is currently registered in all environments. Its response uses `token`, `expires_at`, and nullable `permissions`, following explicit JSON property attributes. The empty GitHubInstallController has no actions or callable routes.

In Development, ASP.NET Core also serves its generated OpenAPI document at `/openapi/v1.json`. `/api/mcp` is the Model Context Protocol HTTP transport registered with `MapMcp`; it is not an entity CRUD route and is not described as a conventional REST operation in `core.yml`. No editor/whiteboard endpoint is implemented.

## Parsing source

Send the source directly with `Content-Type: text/plain; charset=utf-8`. The body is not a JSON wrapper. Supply `language` in the query string. CPP is the only registered language key; matching ignores case and surrounding whitespace.

```sh
curl -X POST 'http://localhost:5160/anatomy/file/parse?language=CPP' \
  -H 'Content-Type: text/plain; charset=utf-8' \
  --data-binary 'class Example { int count; };'
```

The controller reads the body and calls ICodeAnatomyService. CodeAnatomyService builds a Tree-sitter tree, resolves the translator through LanguageAstTranslatorFactory, translates entities, and maps the result with EntityMapper. CppTranslationModule registers CppNodeTranslatorFactory, CppGrammerNormalizer, and CppTranslator. Language modules register their dynamic translator using an uppercase keyed DI registration.

The response is a FileSkeleton with `path` and `signatures`. `path` is empty because no file path is supplied. Each SignatureSkeleton has `name`, `type`, `datatype`, `modifiers`, `internals`, `symbolPath`, and `canReadCode`. Signature kinds are `app`, `class`, `function`, `relation`, `unknown`, `field`, and `parameter`. Fields and parameters have data types; entity signatures have an empty `datatype`. Modifiers are empty and `canReadCode` is false. Symbol paths exclude namespace nodes and application containers.

Class attributes and function parameters appear in `internals`, followed by child entities. Multiple top-level declarations remain separate signatures. Valid source without recognized declarations returns an empty list. C++ translation is limited to the node translators already implemented; CppFunctionNodeTranslator still throws NotImplementedException. This endpoint does not save entities or source code.

Missing/unsupported language, blank source, and syntax errors produce HTTP 400. Service validation errors use `{ "error": "message" }`; automatic ASP.NET query validation can return ValidationProblemDetails. Parser or translator failures produce HTTP 500, with the body determined by the hosting environment. DTOs AppSkeletonResponse, ImplementationResponse, and SymbolReferencesResponse exist, but no endpoints currently return them.

## Design proposals

[canvas-features.md](components/canvas-features.md), [journey.json](schemas/sequence/journey.json), and `architecture.drawio` contain UI or architecture proposals. They do not establish implemented entities or HTTP contracts. Whiteboard persistence, sequence diagrams, architectural constraints, and additional services are not implemented by the endpoints above.
