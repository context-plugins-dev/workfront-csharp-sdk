using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Workfront.Core;
using Workfront.Core.Authentication;
using Workfront.Core.Exceptions;
using Workfront.Core.Models;
using Workfront.Core.Request;
using Workfront.Core.Response;
using Workfront.Errors;
using Workfront.Models;
using Workfront.Requests.Fields;

namespace Workfront.Api;

/// <summary>
/// Field management. Per-record-type quotas: max 500 fields total; max 20 PARAGRAPH (long-text) fields; max 20 FORMULA fields; max 30 REFERENCE fields. Field display names must be unique within a record type and capped at 256 characters. Formula expressions: max 50,000 characters; lookup depth: max 5.
/// </summary>
public sealed class Fields
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Fields(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Create Field
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FieldDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateFieldError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new field in a record type. Subject to limits: max 500 fields per record type, max 20 long-text fields, max 20 formula fields, max 30 reference fields per record type.
    /// </remarks>
    public Task<FieldDto> CreateField(CreateFieldRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/record-types/{recordTypeId}/fields"),
            [new TemplateParam("recordTypeId", request.RecordTypeId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FieldDto>(),
            CreateFieldError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Field
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteFieldError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a field by its ID.
    /// </remarks>
    public Task DeleteField(DeleteFieldRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/fields/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteFieldError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Field
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FieldDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFieldError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a field by its ID.
    /// </remarks>
    public Task<FieldDto> GetField(GetFieldRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/fields/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FieldDto>(),
            GetFieldError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Fields by Record Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CursorResponseFieldDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFieldsByRecordTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a cursor-paginated list of fields for a specific record type.
    /// </remarks>
    public Task<CursorResponseFieldDto> GetFieldsByRecordType(GetFieldsByRecordTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/record-types/{recordTypeId}/fields"),
            [new TemplateParam("recordTypeId", request.RecordTypeId)],
            [new Param("cursor", request.Cursor), new Param("limit", request.Limit)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CursorResponseFieldDto>(),
            GetFieldsByRecordTypeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch Field
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FieldDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchFieldError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Partially update a field using PATCH (merge-patch semantics). Only provided fields will be updated; omitted fields remain unchanged.
    /// </remarks>
    public Task<FieldDto> PatchField(PatchFieldRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/fields/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FieldDto>(),
            PatchFieldError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Field
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FieldDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateFieldError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing field using PUT (full replacement). All fields not provided in the request will be set to null.
    /// </remarks>
    public Task<FieldDto> UpdateField(UpdateFieldRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/fields/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FieldDto>(),
            UpdateFieldError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
