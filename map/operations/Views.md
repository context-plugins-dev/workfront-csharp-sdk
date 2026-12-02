<!-- Generated file — do not edit; regenerated with the SDK. -->

# Views — operations

Accessor: `client.Views` · Source: `src/Workfront/Api/Views.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateView

- **Signature**: `CreateView(CreateViewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordTypeId`, `Body`
- **Returns**: `ViewDto`
- **Error**: `ApiException<CreateViewError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateViewRequest` | `src/Workfront/Requests/Views/CreateViewRequest.cs` |
| `ViewDto` | `src/Workfront/Models/ViewDto.cs` |
| `CreateViewError` | `src/Workfront/Errors/CreateViewError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### DeleteView

- **Signature**: `DeleteView(DeleteViewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteViewError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteViewRequest` | `src/Workfront/Requests/Views/DeleteViewRequest.cs` |
| `DeleteViewError` | `src/Workfront/Errors/DeleteViewError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### GetView

- **Signature**: `GetView(GetViewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ViewDto`
- **Error**: `ApiException<GetViewError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetViewRequest` | `src/Workfront/Requests/Views/GetViewRequest.cs` |
| `ViewDto` | `src/Workfront/Models/ViewDto.cs` |
| `GetViewError` | `src/Workfront/Errors/GetViewError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### GetViewsByRecordType

- **Signature**: `GetViewsByRecordType(GetViewsByRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordTypeId`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `CursorResponseViewDto`
- **Error**: `ApiException<GetViewsByRecordTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetViewsByRecordTypeRequest` | `src/Workfront/Requests/Views/GetViewsByRecordTypeRequest.cs` |
| `CursorResponseViewDto` | `src/Workfront/Models/CursorResponseViewDto.cs` |
| `GetViewsByRecordTypeError` | `src/Workfront/Errors/GetViewsByRecordTypeError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### PatchView

- **Signature**: `PatchView(PatchViewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `ViewDto`
- **Error**: `ApiException<PatchViewError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchViewRequest` | `src/Workfront/Requests/Views/PatchViewRequest.cs` |
| `ViewDto` | `src/Workfront/Models/ViewDto.cs` |
| `PatchViewError` | `src/Workfront/Errors/PatchViewError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### UpdateView

- **Signature**: `UpdateView(UpdateViewRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `ViewDto`
- **Error**: `ApiException<UpdateViewError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateViewRequest` | `src/Workfront/Requests/Views/UpdateViewRequest.cs` |
| `ViewDto` | `src/Workfront/Models/ViewDto.cs` |
| `UpdateViewError` | `src/Workfront/Errors/UpdateViewError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

