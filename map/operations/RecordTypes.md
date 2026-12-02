<!-- Generated file — do not edit; regenerated with the SDK. -->

# RecordTypes — operations

Accessor: `client.RecordTypes` · Source: `src/Workfront/Api/RecordTypes.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRecordType

- **Signature**: `CreateRecordType(CreateRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`, `Body`
- **Query params (wire ← C#)**: `sectionIndex` ← `SectionIndex`
- **Returns**: `RecordTypeDto2`
- **Error**: `ApiException<CreateRecordTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRecordTypeRequest` | `src/Workfront/Requests/RecordTypes/CreateRecordTypeRequest.cs` |
| `RecordTypeBaseDto` | `src/Workfront/Models/RecordTypeBaseDto.cs` |
| `RecordTypeDto2` | `src/Workfront/Models/RecordTypeDto2.cs` |
| `CreateRecordTypeError` | `src/Workfront/Errors/CreateRecordTypeError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### DeleteRecordType

- **Signature**: `DeleteRecordType(DeleteRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteRecordTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRecordTypeRequest` | `src/Workfront/Requests/RecordTypes/DeleteRecordTypeRequest.cs` |
| `DeleteRecordTypeError` | `src/Workfront/Errors/DeleteRecordTypeError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### DetachRecordTypeFromWorkspace

- **Signature**: `DetachRecordTypeFromWorkspace(DetachRecordTypeFromWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`, `RecordTypeId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DetachRecordTypeFromWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachRecordTypeFromWorkspaceRequest` | `src/Workfront/Requests/RecordTypes/DetachRecordTypeFromWorkspaceRequest.cs` |
| `DetachRecordTypeFromWorkspaceError` | `src/Workfront/Errors/DetachRecordTypeFromWorkspaceError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### GetGlobalRecordTypes

- **Signature**: `GetGlobalRecordTypes(GetGlobalRecordTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `CursorResponseRecordTypeDto`
- **Error**: `ApiException<GetGlobalRecordTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGlobalRecordTypesRequest` | `src/Workfront/Requests/RecordTypes/GetGlobalRecordTypesRequest.cs` |
| `CursorResponseRecordTypeDto` | `src/Workfront/Models/CursorResponseRecordTypeDto.cs` |
| `GetGlobalRecordTypesError` | `src/Workfront/Errors/GetGlobalRecordTypesError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### GetRecordType

- **Signature**: `GetRecordType(GetRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `attributes` ← `Attributes`
- **Returns**: `RecordTypeDto`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetRecordTypeRequest` | `src/Workfront/Requests/RecordTypes/GetRecordTypeRequest.cs` |
| `RecordTypeDto` | `src/Workfront/Models/RecordTypeDto.cs` |

### GetRecordTypes

- **Signature**: `GetRecordTypes(GetRecordTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Query params (wire ← C#)**: `workspaceId` ← `WorkspaceId`, `attributes` ← `Attributes`
- **Returns**: `IReadOnlyList<RecordTypeDto>`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetRecordTypesRequest` | `src/Workfront/Requests/RecordTypes/GetRecordTypesRequest.cs` |
| `RecordTypeDto` | `src/Workfront/Models/RecordTypeDto.cs` |

### GetRecordTypesByWorkspace

- **Signature**: `GetRecordTypesByWorkspace(GetRecordTypesByWorkspaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkspaceId`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `CursorResponseRecordTypeDto`
- **Error**: `ApiException<GetRecordTypesByWorkspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRecordTypesByWorkspaceRequest` | `src/Workfront/Requests/RecordTypes/GetRecordTypesByWorkspaceRequest.cs` |
| `CursorResponseRecordTypeDto` | `src/Workfront/Models/CursorResponseRecordTypeDto.cs` |
| `GetRecordTypesByWorkspaceError` | `src/Workfront/Errors/GetRecordTypesByWorkspaceError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### GetV2RecordTypesById

- **Signature**: `GetV2RecordTypesById(GetV2RecordTypesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `scopeWorkspaceId` ← `ScopeWorkspaceId`
- **Returns**: `RecordTypeDto2`
- **Error**: `ApiException<GetV2RecordTypesByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV2RecordTypesByIdRequest` | `src/Workfront/Requests/RecordTypes/GetV2RecordTypesByIdRequest.cs` |
| `RecordTypeDto2` | `src/Workfront/Models/RecordTypeDto2.cs` |
| `GetV2RecordTypesByIdError` | `src/Workfront/Errors/GetV2RecordTypesByIdError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### PatchRecordType

- **Signature**: `PatchRecordType(PatchRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Query params (wire ← C#)**: `scopeWorkspaceId` ← `ScopeWorkspaceId`
- **Returns**: `RecordTypeDto2`
- **Error**: `ApiException<PatchRecordTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchRecordTypeRequest` | `src/Workfront/Requests/RecordTypes/PatchRecordTypeRequest.cs` |
| `RecordTypeDto2` | `src/Workfront/Models/RecordTypeDto2.cs` |
| `PatchRecordTypeError` | `src/Workfront/Errors/PatchRecordTypeError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### UpdateRecordType

- **Signature**: `UpdateRecordType(UpdateRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Query params (wire ← C#)**: `scopeWorkspaceId` ← `ScopeWorkspaceId`
- **Returns**: `RecordTypeDto2`
- **Error**: `ApiException<UpdateRecordTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRecordTypeRequest` | `src/Workfront/Requests/RecordTypes/UpdateRecordTypeRequest.cs` |
| `RecordTypeDto2` | `src/Workfront/Models/RecordTypeDto2.cs` |
| `UpdateRecordTypeError` | `src/Workfront/Errors/UpdateRecordTypeError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

