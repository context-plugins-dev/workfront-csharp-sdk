using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Workfront.Core;
using Workfront.Core.Authentication;
using Workfront.Core.ErrorResponse;
using Workfront.Core.Exceptions;
using Workfront.Core.Models;
using Workfront.Core.Request;
using Workfront.Core.Response;
using Workfront.Errors;
using Workfront.Models;
using Workfront.Requests.Records;

namespace Workfront.Api;

/// <summary>
/// Record Controller
/// </summary>
public sealed class Records
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Records(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Bulk Create Records
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecordBulkResponseDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BulkCreateRecordsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create multiple records in a record type in a single request. Limited to 100 records per request.
    /// </remarks>
    public Task<RecordBulkResponseDto> BulkCreateRecords(BulkCreateRecordsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/record-types/{recordTypeId}/records/bulk"),
            [new TemplateParam("recordTypeId", request.RecordTypeId)],
            [new Param("aliased", request.Aliased)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RecordBulkResponseDto>(),
            BulkCreateRecordsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Bulk Delete Records
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecordBulkResponseDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BulkDeleteRecordsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete multiple records by their IDs in a single request. Limited to 100 records per request.
    /// </remarks>
    public Task<RecordBulkResponseDto> BulkDeleteRecords(BulkDeleteRecordsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/record-types/{recordTypeId}/records/bulk"),
            [new TemplateParam("recordTypeId", request.RecordTypeId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RecordBulkResponseDto>(),
            BulkDeleteRecordsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Bulk Patch Records
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecordBulkResponseDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BulkPatchRecordsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Partially update multiple records using PATCH semantics (merge-patch). Only provided fields are updated; omitted fields remain unchanged. Each record must include an id. Limited to 100 records per request.
    /// </remarks>
    public Task<RecordBulkResponseDto> BulkPatchRecords(BulkPatchRecordsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/record-types/{recordTypeId}/records/bulk"),
            [new TemplateParam("recordTypeId", request.RecordTypeId)],
            [new Param("aliased", request.Aliased)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RecordBulkResponseDto>(),
            BulkPatchRecordsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Bulk Update Records
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecordBulkResponseDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BulkUpdateRecordsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update multiple records using PUT semantics (full replacement). All fields not provided will be set to null. Each record must include an id. Limited to 100 records per request.
    /// </remarks>
    public Task<RecordBulkResponseDto> BulkUpdateRecords(BulkUpdateRecordsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/record-types/{recordTypeId}/records/bulk"),
            [new TemplateParam("recordTypeId", request.RecordTypeId)],
            [new Param("aliased", request.Aliased)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RecordBulkResponseDto>(),
            BulkUpdateRecordsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecordDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new record with the given details.
    /// </remarks>
    public Task<RecordDto> CreateRecord(CreateRecordRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/records"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RecordDto>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Record by ID
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a specific record by its ID.
    /// </remarks>
    public Task DeleteRecord(DeleteRecordRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/records/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete thumbnail on record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteThumbnailError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove the record's thumbnail. Idempotent — succeeds with 204 even when no thumbnail is set.
    /// </remarks>
    public Task DeleteThumbnail(DeleteThumbnailRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/records/{id}/thumbnail"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteThumbnailError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteV2RecordsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a record by its ID.
    /// </remarks>
    public Task DeleteV2RecordsById(DeleteV2RecordsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/records/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteV2RecordsByIdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Record Field Change History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CursorResponseHistoryEntryDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a cursor-paginated list of field change events for a specific record.
    /// </remarks>
    public Task<CursorResponseHistoryEntryDto> GetHistory(GetHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/records/{id}/history"),
            [new TemplateParam("id", request.Id)],
            [new Param("cursor", request.Cursor), new Param("limit", request.Limit)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CursorResponseHistoryEntryDto>(),
            GetHistoryError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecordDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a specific record by its ID along with optional attributes.
    /// </remarks>
    public Task<RecordDto> GetRecord(GetRecordRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/records/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("aliased", request.Aliased), new Param("attributes", request.Attributes)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RecordDto>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Records by Record Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PageRecordDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRecordsByRecordTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a page-based paginated list of records for a specific record type. Uses standard page/size query parameters (default page=0, size=20, sorted by createdAt).
    /// </remarks>
    public Task<PageRecordDto> GetRecordsByRecordType(GetRecordsByRecordTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/record-types/{recordTypeId}/records"),
            [new TemplateParam("recordTypeId", request.RecordTypeId)],
            [new Param("page", request.Page), new Param("size", request.Size), new Param("sort", request.Sort)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PageRecordDto>(),
            GetRecordsByRecordTypeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Records (GET)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecordSearchPageDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV2RecordTypesByRecordTypeIdRecordsSearchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Search records using query parameters. Accepts a JSON filter string using the composite filter pattern, field projection, and alias-based field access. Returns page-based paginated records along with group information.
    /// </remarks>
    public Task<RecordSearchPageDto> GetV2RecordTypesByRecordTypeIdRecordsSearch(GetV2RecordTypesByRecordTypeIdRecordsSearchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/record-types/{recordTypeId}/records/search"),
            [new TemplateParam("recordTypeId", request.RecordTypeId)],
            [
                new Param("recordTypeAlias", request.RecordTypeAlias),
                new Param("aliased", request.Aliased),
                new Param("filter", request.Filter),
                new Param("groupingFieldIds", request.GroupingFieldIds),
                new Param("scopeWorkspaceIds", request.ScopeWorkspaceIds),
                new Param("globalRecordTypeWorkspaceFieldId", request.GlobalRecordTypeWorkspaceFieldId),
                new Param("fieldIds", request.FieldIds),
                new Param("fieldAliases", request.FieldAliases),
                new Param("page", request.Page),
                new Param("size", request.Size),
                new Param("sort", request.Sort),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RecordSearchPageDto>(),
            GetV2RecordTypesByRecordTypeIdRecordsSearchError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecordDto2"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV2RecordsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a record by its ID.
    /// </remarks>
    public Task<RecordDto2> GetV2RecordsById(GetV2RecordsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/records/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RecordDto2>(),
            GetV2RecordsByIdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Move Records
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecordBulkResponseDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MoveRecordsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Reorder one or more records within a record type by specifying where to place them. Provide exactly one of putAfterRecordId (place after) or putBeforeRecordId (place before). Maximum 100 records per request. Requires EDIT permission on the record type. Move is all-or-nothing: on failure, no records are reordered.
    /// </remarks>
    public Task<RecordBulkResponseDto> MoveRecords(MoveRecordsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/record-types/{recordTypeId}/records/move"),
            [new TemplateParam("recordTypeId", request.RecordTypeId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RecordBulkResponseDto>(),
            MoveRecordsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch Record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecordDto2"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchRecordError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Partially update an existing record using PATCH (merge-patch semantics). Only provided fields will be updated; omitted fields remain unchanged. Setting a field value to JSON null (e.g. {"data":{"F123":null}}) explicitly clears that field; omitting the key leaves the field untouched. For list-type fields (connections, multi-select), you can use operational updates: [{"op": "add", "value": [...]}, {"op": "remove", "value": [...]}].
    /// </remarks>
    public Task<RecordDto2> PatchRecord(PatchRecordRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/records/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RecordDto2>(),
            PatchRecordError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecordDto2"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV2RecordTypesByRecordTypeIdRecordsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new record in a record type. Subject to limits: max 25,000 records per record type.
    /// </remarks>
    public Task<RecordDto2> PostV2RecordTypesByRecordTypeIdRecords(PostV2RecordTypesByRecordTypeIdRecordsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/record-types/{recordTypeId}/records"),
            [new TemplateParam("recordTypeId", request.RecordTypeId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RecordDto2>(),
            PostV2RecordTypesByRecordTypeIdRecordsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Records (POST)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecordSearchPageDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV2RecordTypesByRecordTypeIdRecordsSearchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Search records using the composite filter pattern with strongly-typed conditions. Supports recursive AND/OR filter nesting, sorting, grouping, field projection, and alias-based field access. Returns page-based paginated records along with group information.
    /// </remarks>
    public Task<RecordSearchPageDto> PostV2RecordTypesByRecordTypeIdRecordsSearch(PostV2RecordTypesByRecordTypeIdRecordsSearchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/record-types/{recordTypeId}/records/search"),
            [new TemplateParam("recordTypeId", request.RecordTypeId)],
            [
                new Param("aliased", request.Aliased),
                new Param("fieldIds", request.FieldIds),
                new Param("fieldAliases", request.FieldAliases),
                new Param("page", request.Page),
                new Param("size", request.Size),
                new Param("sort", request.Sort),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RecordSearchPageDto>(),
            PostV2RecordTypesByRecordTypeIdRecordsSearchError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecordDto2"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutV2RecordsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing record using PUT (full replacement). All fields not provided in the request will be set to null.
    /// </remarks>
    public Task<RecordDto2> PutV2RecordsById(PutV2RecordsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/records/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RecordDto2>(),
            PutV2RecordsByIdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Records by field values
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GroupedRecordsDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Search for records based on specific field values.
    /// </remarks>
    public Task<GroupedRecordsDto> SearchRecordsGet(SearchRecordsGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/records/search"),
            [],
            [
                new Param("recordTypeId", request.RecordTypeId),
                new Param("recordTypeAlias", request.RecordTypeAlias),
                new Param("aliased", request.Aliased),
                new Param("filters", request.Filters),
                new Param("groupingFieldIds", request.GroupingFieldIds),
                new Param("offset", request.Offset),
                new Param("limit", request.Limit),
                new Param("rowOrderViewId", request.RowOrderViewId),
                new Param("attributes", request.Attributes),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GroupedRecordsDto>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Records by field values
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GroupedRecordsDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Search for records based on specific field values.
    /// </remarks>
    public Task<GroupedRecordsDto> SearchRecordsPost(SearchRecordsPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/records/search"),
            [],
            [
                new Param("recordTypeAlias", request.RecordTypeAlias),
                new Param("aliased", request.Aliased),
                new Param("attributes", request.Attributes),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GroupedRecordsDto>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecordDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing record with the given ID and details.
    /// </remarks>
    public Task<RecordDto> UpdateRecord(UpdateRecordRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/records/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RecordDto>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upload thumbnail on record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecordDto2"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UploadThumbnailError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Replace the record's thumbnail with the uploaded image. Each successful upload produces a new URL, even for identical content.
    /// </remarks>
    public Task<RecordDto2> UploadThumbnail(UploadThumbnailRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/records/{id}/thumbnail"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormRequest.Create(new MultipartParam("file", request.File)),
            JsonResponse.Create<RecordDto2>(),
            UploadThumbnailError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
