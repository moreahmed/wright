# Canvas UI and backend model mapping

The canvas and sequence views are design proposals. The backend currently exposes source parsing, health, a GitHub installation token helper, and an MCP transport. It has no whiteboard/editor CRUD or sequence endpoints.

## Entity view

| Canvas concept | Current backend representation |
| --- | --- |
| Application/container | ApplicationEntity |
| Class | ClassEntity; `attributes` contains fields |
| Method/function | FunctionEntity in its owner's `children`; `parameters` contains parameter values |
| Field | AttributeField with `name` and `type` |
| Parameter | FunctionParameter with `name` and `type` |
| Connection | RelationEntity with source/target IDs and nullable references; `type` is Uses (0) |

All entities share `id`, `name`, `parentId`, `parent`, and `children`. Whiteboard positions, z-index, display tags, return types, field defaults, and source/destination link styles are not stored on these models. A canvas needs its own presentation state for those features.

`POST /anatomy/file/parse?language=CPP` returns a FileSkeleton with nested SignatureSkeleton DTOs, rather than entity graphs. Use `signatures` and `internals` for the parsed hierarchy. Fields and parameters carry `datatype`; `symbolPath` contains ancestor/symbol names without namespaces or application containers. The current response has empty modifiers, no file path, and `canReadCode: false`.

## Sequence view (planned)

A timeline, actors, and calls are proposed UI concepts. There is no backend Journey, Timeline, Actor, or Call entity and no sequence HTTP route. The legacy journey schema is explicitly marked as a proposal. Current function relationships may use RelationEntity with Uses, but do not store sequence order, protocol, arguments, results, or asynchronous-call metadata.
