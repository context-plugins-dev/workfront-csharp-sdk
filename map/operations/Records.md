<!-- Generated file — do not edit; regenerated with the SDK. -->

# Records — operations

Accessor: `client.Records` · Source: `src/Workfront/Api/Records.cs` · 22 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BulkCreateRecords

- **Signature**: `BulkCreateRecords(BulkCreateRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordTypeId`, `Body`
- **Query params (wire ← C#)**: `aliased` ← `Aliased`
- **Returns**: `RecordBulkResponseDto`
- **Error**: `ApiException<BulkCreateRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BulkCreateRecordsRequest` | `src/Workfront/Requests/Records/BulkCreateRecordsRequest.cs` |
| `RecordBaseDto` | `src/Workfront/Models/RecordBaseDto.cs` |
| `RecordBulkResponseDto` | `src/Workfront/Models/RecordBulkResponseDto.cs` |
| `BulkCreateRecordsError` | `src/Workfront/Errors/BulkCreateRecordsError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### BulkDeleteRecords

- **Signature**: `BulkDeleteRecords(BulkDeleteRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordTypeId`, `Body`
- **Returns**: `RecordBulkResponseDto`
- **Error**: `ApiException<BulkDeleteRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BulkDeleteRecordsRequest` | `src/Workfront/Requests/Records/BulkDeleteRecordsRequest.cs` |
| `BulkDeleteRequestDto` | `src/Workfront/Models/BulkDeleteRequestDto.cs` |
| `RecordBulkResponseDto` | `src/Workfront/Models/RecordBulkResponseDto.cs` |
| `BulkDeleteRecordsError` | `src/Workfront/Errors/BulkDeleteRecordsError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### BulkPatchRecords

- **Signature**: `BulkPatchRecords(BulkPatchRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordTypeId`, `Body`
- **Query params (wire ← C#)**: `aliased` ← `Aliased`
- **Returns**: `RecordBulkResponseDto`
- **Error**: `ApiException<BulkPatchRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BulkPatchRecordsRequest` | `src/Workfront/Requests/Records/BulkPatchRecordsRequest.cs` |
| `RecordBaseDto` | `src/Workfront/Models/RecordBaseDto.cs` |
| `RecordBulkResponseDto` | `src/Workfront/Models/RecordBulkResponseDto.cs` |
| `BulkPatchRecordsError` | `src/Workfront/Errors/BulkPatchRecordsError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### BulkUpdateRecords

- **Signature**: `BulkUpdateRecords(BulkUpdateRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordTypeId`, `Body`
- **Query params (wire ← C#)**: `aliased` ← `Aliased`
- **Returns**: `RecordBulkResponseDto`
- **Error**: `ApiException<BulkUpdateRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BulkUpdateRecordsRequest` | `src/Workfront/Requests/Records/BulkUpdateRecordsRequest.cs` |
| `RecordBaseDto` | `src/Workfront/Models/RecordBaseDto.cs` |
| `RecordBulkResponseDto` | `src/Workfront/Models/RecordBulkResponseDto.cs` |
| `BulkUpdateRecordsError` | `src/Workfront/Errors/BulkUpdateRecordsError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### CreateRecord

- **Signature**: `CreateRecord(CreateRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `RecordDto`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateRecordRequest` | `src/Workfront/Requests/Records/CreateRecordRequest.cs` |
| `RecordDto` | `src/Workfront/Models/RecordDto.cs` |

### DeleteRecord

- **Signature**: `DeleteRecord(DeleteRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteRecordRequest` | `src/Workfront/Requests/Records/DeleteRecordRequest.cs` |

### DeleteThumbnail

- **Signature**: `DeleteThumbnail(DeleteThumbnailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteThumbnailError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteThumbnailRequest` | `src/Workfront/Requests/Records/DeleteThumbnailRequest.cs` |
| `DeleteThumbnailError` | `src/Workfront/Errors/DeleteThumbnailError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### DeleteV2RecordsById

- **Signature**: `DeleteV2RecordsById(DeleteV2RecordsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteV2RecordsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteV2RecordsByIdRequest` | `src/Workfront/Requests/Records/DeleteV2RecordsByIdRequest.cs` |
| `DeleteV2RecordsByIdError` | `src/Workfront/Errors/DeleteV2RecordsByIdError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### GetHistory

- **Signature**: `GetHistory(GetHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `CursorResponseHistoryEntryDto`
- **Error**: `ApiException<GetHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHistoryRequest` | `src/Workfront/Requests/Records/GetHistoryRequest.cs` |
| `CursorResponseHistoryEntryDto` | `src/Workfront/Models/CursorResponseHistoryEntryDto.cs` |
| `GetHistoryError` | `src/Workfront/Errors/GetHistoryError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### GetRecord

- **Signature**: `GetRecord(GetRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `aliased` ← `Aliased`, `attributes` ← `Attributes`
- **Returns**: `RecordDto`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetRecordRequest` | `src/Workfront/Requests/Records/GetRecordRequest.cs` |
| `RecordDto` | `src/Workfront/Models/RecordDto.cs` |

### GetRecordsByRecordType

- **Signature**: `GetRecordsByRecordType(GetRecordsByRecordTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordTypeId`
- **Query params (wire ← C#)**: `page` ← `Page`, `size` ← `Size`, `sort` ← `Sort`
- **Returns**: `PageRecordDto`
- **Error**: `ApiException<GetRecordsByRecordTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRecordsByRecordTypeRequest` | `src/Workfront/Requests/Records/GetRecordsByRecordTypeRequest.cs` |
| `PageRecordDto` | `src/Workfront/Models/PageRecordDto.cs` |
| `GetRecordsByRecordTypeError` | `src/Workfront/Errors/GetRecordsByRecordTypeError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### GetV2RecordTypesByRecordTypeIdRecordsSearch

- **Signature**: `GetV2RecordTypesByRecordTypeIdRecordsSearch(GetV2RecordTypesByRecordTypeIdRecordsSearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordTypeId`
- **Query params (wire ← C#)**: `recordTypeAlias` ← `RecordTypeAlias`, `aliased` ← `Aliased`, `filter` ← `Filter`, `groupingFieldIds` ← `GroupingFieldIds`, `scopeWorkspaceIds` ← `ScopeWorkspaceIds`, `globalRecordTypeWorkspaceFieldId` ← `GlobalRecordTypeWorkspaceFieldId`, `fieldIds` ← `FieldIds`, `fieldAliases` ← `FieldAliases`, `page` ← `Page`, `size` ← `Size`, `sort` ← `Sort`
- **Returns**: `RecordSearchPageDto`
- **Error**: `ApiException<GetV2RecordTypesByRecordTypeIdRecordsSearchError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV2RecordTypesByRecordTypeIdRecordsSearchRequest` | `src/Workfront/Requests/Records/GetV2RecordTypesByRecordTypeIdRecordsSearchRequest.cs` |
| `RecordSearchPageDto` | `src/Workfront/Models/RecordSearchPageDto.cs` |
| `GetV2RecordTypesByRecordTypeIdRecordsSearchError` | `src/Workfront/Errors/GetV2RecordTypesByRecordTypeIdRecordsSearchError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### GetV2RecordsById

- **Signature**: `GetV2RecordsById(GetV2RecordsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `RecordDto2`
- **Error**: `ApiException<GetV2RecordsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV2RecordsByIdRequest` | `src/Workfront/Requests/Records/GetV2RecordsByIdRequest.cs` |
| `RecordDto2` | `src/Workfront/Models/RecordDto2.cs` |
| `GetV2RecordsByIdError` | `src/Workfront/Errors/GetV2RecordsByIdError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### MoveRecords

- **Signature**: `MoveRecords(MoveRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordTypeId`, `Body`
- **Returns**: `RecordBulkResponseDto`
- **Error**: `ApiException<MoveRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MoveRecordsRequest` | `src/Workfront/Requests/Records/MoveRecordsRequest.cs` |
| `MoveRecordsRequestDto` | `src/Workfront/Models/MoveRecordsRequestDto.cs` |
| `RecordBulkResponseDto` | `src/Workfront/Models/RecordBulkResponseDto.cs` |
| `MoveRecordsError` | `src/Workfront/Errors/MoveRecordsError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### PatchRecord

- **Signature**: `PatchRecord(PatchRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `RecordDto2`
- **Error**: `ApiException<PatchRecordError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 409, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchRecordRequest` | `src/Workfront/Requests/Records/PatchRecordRequest.cs` |
| `RecordBaseDto` | `src/Workfront/Models/RecordBaseDto.cs` |
| `RecordDto2` | `src/Workfront/Models/RecordDto2.cs` |
| `PatchRecordError` | `src/Workfront/Errors/PatchRecordError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### PostV2RecordTypesByRecordTypeIdRecords

- **Signature**: `PostV2RecordTypesByRecordTypeIdRecords(PostV2RecordTypesByRecordTypeIdRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordTypeId`, `Body`
- **Returns**: `RecordDto2`
- **Error**: `ApiException<PostV2RecordTypesByRecordTypeIdRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV2RecordTypesByRecordTypeIdRecordsRequest` | `src/Workfront/Requests/Records/PostV2RecordTypesByRecordTypeIdRecordsRequest.cs` |
| `RecordBaseDto` | `src/Workfront/Models/RecordBaseDto.cs` |
| `RecordDto2` | `src/Workfront/Models/RecordDto2.cs` |
| `PostV2RecordTypesByRecordTypeIdRecordsError` | `src/Workfront/Errors/PostV2RecordTypesByRecordTypeIdRecordsError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### PostV2RecordTypesByRecordTypeIdRecordsSearch

- **Signature**: `PostV2RecordTypesByRecordTypeIdRecordsSearch(PostV2RecordTypesByRecordTypeIdRecordsSearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordTypeId`, `Body`
- **Query params (wire ← C#)**: `aliased` ← `Aliased`, `fieldIds` ← `FieldIds`, `fieldAliases` ← `FieldAliases`, `page` ← `Page`, `size` ← `Size`, `sort` ← `Sort`
- **Returns**: `RecordSearchPageDto`
- **Error**: `ApiException<PostV2RecordTypesByRecordTypeIdRecordsSearchError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV2RecordTypesByRecordTypeIdRecordsSearchRequest` | `src/Workfront/Requests/Records/PostV2RecordTypesByRecordTypeIdRecordsSearchRequest.cs` |
| `RecordSearchRequestDto` | `src/Workfront/Models/RecordSearchRequestDto.cs` |
| `RecordSearchPageDto` | `src/Workfront/Models/RecordSearchPageDto.cs` |
| `PostV2RecordTypesByRecordTypeIdRecordsSearchError` | `src/Workfront/Errors/PostV2RecordTypesByRecordTypeIdRecordsSearchError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### PutV2RecordsById

- **Signature**: `PutV2RecordsById(PutV2RecordsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `RecordDto2`
- **Error**: `ApiException<PutV2RecordsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 409, 422, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutV2RecordsByIdRequest` | `src/Workfront/Requests/Records/PutV2RecordsByIdRequest.cs` |
| `RecordBaseDto` | `src/Workfront/Models/RecordBaseDto.cs` |
| `RecordDto2` | `src/Workfront/Models/RecordDto2.cs` |
| `PutV2RecordsByIdError` | `src/Workfront/Errors/PutV2RecordsByIdError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

### SearchRecordsGet

- **Signature**: `SearchRecordsGet(SearchRecordsGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `recordTypeId` ← `RecordTypeId`, `recordTypeAlias` ← `RecordTypeAlias`, `aliased` ← `Aliased`, `filters` ← `Filters`, `groupingFieldIds` ← `GroupingFieldIds`, `offset` ← `Offset`, `limit` ← `Limit`, `rowOrderViewId` ← `RowOrderViewId`, `attributes` ← `Attributes`
- **Returns**: `GroupedRecordsDto`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `SearchRecordsGetRequest` | `src/Workfront/Requests/Records/SearchRecordsGetRequest.cs` |
| `GroupedRecordsDto` | `src/Workfront/Models/GroupedRecordsDto.cs` |

### SearchRecordsPost

- **Signature**: `SearchRecordsPost(SearchRecordsPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Query params (wire ← C#)**: `recordTypeAlias` ← `RecordTypeAlias`, `aliased` ← `Aliased`, `attributes` ← `Attributes`
- **Returns**: `GroupedRecordsDto`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `SearchRecordsPostRequest` | `src/Workfront/Requests/Records/SearchRecordsPostRequest.cs` |
| `RecordSearchDto` | `src/Workfront/Models/RecordSearchDto.cs` |
| `GroupedRecordsDto` | `src/Workfront/Models/GroupedRecordsDto.cs` |

### UpdateRecord

- **Signature**: `UpdateRecord(UpdateRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `RecordDto`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateRecordRequest` | `src/Workfront/Requests/Records/UpdateRecordRequest.cs` |
| `RecordDto` | `src/Workfront/Models/RecordDto.cs` |

### UploadThumbnail

- **Signature**: `UploadThumbnail(UploadThumbnailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `File`
- **Returns**: `RecordDto2`
- **Error**: `ApiException<UploadThumbnailError>` — **Case A (typed)**
- **Error accessors**: `TryGetV2ProblemDetail([NotNullWhen(true)] out V2ProblemDetail? value)` [400, 401, 403, 404, 413, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UploadThumbnailRequest` | `src/Workfront/Requests/Records/UploadThumbnailRequest.cs` |
| `RecordDto2` | `src/Workfront/Models/RecordDto2.cs` |
| `UploadThumbnailError` | `src/Workfront/Errors/UploadThumbnailError.cs` |
| `V2ProblemDetail` | `src/Workfront/Models/V2ProblemDetail.cs` |

