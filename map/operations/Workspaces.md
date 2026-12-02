<!-- Generated file — do not edit; regenerated with the SDK. -->

# Workspaces — operations

Accessor: `client.Workspaces` · Source: `src/Workfront/Api/Workspaces.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateWorkspace

- **Signature**: `CreateWorkspace(CreateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `WorkspaceBaseDto`
- **Error**: `ApiException<CreateWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWorkspaceRequest` | `src/Workfront/Requests/Workspaces/CreateWorkspaceRequest.cs` |
| `WorkspaceBaseDto` | `src/Workfront/Models/WorkspaceBaseDto.cs` |
| `CreateWorkspaceError` | `src/Workfront/Errors/CreateWorkspaceError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### DeleteWorkspace

- **Signature**: `DeleteWorkspace(DeleteWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWorkspaceRequest` | `src/Workfront/Requests/Workspaces/DeleteWorkspaceRequest.cs` |
| `DeleteWorkspaceError` | `src/Workfront/Errors/DeleteWorkspaceError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### GetV2Workspaces

- **Signature**: `GetV2Workspaces(GetV2WorkspacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `CursorResponseWorkspaceDto`
- **Error**: `ApiException<GetV2WorkspacesError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [401, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV2WorkspacesRequest` | `src/Workfront/Requests/Workspaces/GetV2WorkspacesRequest.cs` |
| `CursorResponseWorkspaceDto` | `src/Workfront/Models/CursorResponseWorkspaceDto.cs` |
| `GetV2WorkspacesError` | `src/Workfront/Errors/GetV2WorkspacesError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### GetV2WorkspacesById

- **Signature**: `GetV2WorkspacesById(GetV2WorkspacesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `WorkspaceBaseDto`
- **Error**: `ApiException<GetV2WorkspacesByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV2WorkspacesByIdRequest` | `src/Workfront/Requests/Workspaces/GetV2WorkspacesByIdRequest.cs` |
| `WorkspaceBaseDto` | `src/Workfront/Models/WorkspaceBaseDto.cs` |
| `GetV2WorkspacesByIdError` | `src/Workfront/Errors/GetV2WorkspacesByIdError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### GetWorkspace

- **Signature**: `GetWorkspace(GetWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `attributes` ← `Attributes`
- **Returns**: `WorkspaceDto`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetWorkspaceRequest` | `src/Workfront/Requests/Workspaces/GetWorkspaceRequest.cs` |
| `WorkspaceDto` | `src/Workfront/Models/WorkspaceDto.cs` |

### GetWorkspaces

- **Signature**: `GetWorkspaces(GetWorkspacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `attributes` ← `Attributes`
- **Returns**: `WorkspaceListDto`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetWorkspacesRequest` | `src/Workfront/Requests/Workspaces/GetWorkspacesRequest.cs` |
| `WorkspaceListDto` | `src/Workfront/Models/WorkspaceListDto.cs` |

### PatchWorkspace

- **Signature**: `PatchWorkspace(PatchWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `WorkspaceBaseDto`
- **Error**: `ApiException<PatchWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchWorkspaceRequest` | `src/Workfront/Requests/Workspaces/PatchWorkspaceRequest.cs` |
| `WorkspaceBaseDto` | `src/Workfront/Models/WorkspaceBaseDto.cs` |
| `PatchWorkspaceError` | `src/Workfront/Errors/PatchWorkspaceError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### UpdateWorkspace

- **Signature**: `UpdateWorkspace(UpdateWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `WorkspaceBaseDto`
- **Error**: `ApiException<UpdateWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWorkspaceRequest` | `src/Workfront/Requests/Workspaces/UpdateWorkspaceRequest.cs` |
| `WorkspaceBaseDto` | `src/Workfront/Models/WorkspaceBaseDto.cs` |
| `UpdateWorkspaceError` | `src/Workfront/Errors/UpdateWorkspaceError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

