<!-- Generated file — do not edit; regenerated with the SDK. -->

# Fields — operations

Accessor: `client.Fields` · Source: `src/Workfront/Api/Fields.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateField

- **Signature**: `CreateField(CreateFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordTypeId`, `Body`
- **Returns**: `FieldDto`
- **Error**: `ApiException<CreateFieldError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFieldRequest` | `src/Workfront/Requests/Fields/CreateFieldRequest.cs` |
| `FieldDto` | `src/Workfront/Models/FieldDto.cs` |
| `CreateFieldError` | `src/Workfront/Errors/CreateFieldError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### DeleteField

- **Signature**: `DeleteField(DeleteFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteFieldError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFieldRequest` | `src/Workfront/Requests/Fields/DeleteFieldRequest.cs` |
| `DeleteFieldError` | `src/Workfront/Errors/DeleteFieldError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### GetField

- **Signature**: `GetField(GetFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FieldDto`
- **Error**: `ApiException<GetFieldError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFieldRequest` | `src/Workfront/Requests/Fields/GetFieldRequest.cs` |
| `FieldDto` | `src/Workfront/Models/FieldDto.cs` |
| `GetFieldError` | `src/Workfront/Errors/GetFieldError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### GetFieldsByRecordType

- **Signature**: `GetFieldsByRecordType(GetFieldsByRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordTypeId`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `CursorResponseFieldDto`
- **Error**: `ApiException<GetFieldsByRecordTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFieldsByRecordTypeRequest` | `src/Workfront/Requests/Fields/GetFieldsByRecordTypeRequest.cs` |
| `CursorResponseFieldDto` | `src/Workfront/Models/CursorResponseFieldDto.cs` |
| `GetFieldsByRecordTypeError` | `src/Workfront/Errors/GetFieldsByRecordTypeError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### PatchField

- **Signature**: `PatchField(PatchFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `FieldDto`
- **Error**: `ApiException<PatchFieldError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchFieldRequest` | `src/Workfront/Requests/Fields/PatchFieldRequest.cs` |
| `FieldDto` | `src/Workfront/Models/FieldDto.cs` |
| `PatchFieldError` | `src/Workfront/Errors/PatchFieldError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### UpdateField

- **Signature**: `UpdateField(UpdateFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `FieldDto`
- **Error**: `ApiException<UpdateFieldError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFieldRequest` | `src/Workfront/Requests/Fields/UpdateFieldRequest.cs` |
| `FieldDto` | `src/Workfront/Models/FieldDto.cs` |
| `UpdateFieldError` | `src/Workfront/Errors/UpdateFieldError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

