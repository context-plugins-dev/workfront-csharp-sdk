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
using Workfront.Requests.Views;

namespace Workfront.Api;

/// <summary>
/// View management. Limits: max 100 personal views per record type; max 255 characters for view name.
/// </summary>
public sealed class Views
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Views(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Create View
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ViewDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateViewError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new view for a record type. Subject to limits: max 100 personal views per record type.
    /// </remarks>
    public Task<ViewDto> CreateView(CreateViewRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/record-types/{recordTypeId}/views"),
            [new TemplateParam("recordTypeId", request.RecordTypeId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ViewDto>(),
            CreateViewError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete View
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteViewError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a view by its ID.
    /// </remarks>
    public Task DeleteView(DeleteViewRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/views/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteViewError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get View
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ViewDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetViewError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a view by its ID.
    /// </remarks>
    public Task<ViewDto> GetView(GetViewRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/views/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ViewDto>(),
            GetViewError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Views by Record Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CursorResponseViewDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetViewsByRecordTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a cursor-paginated list of views for a specific record type.
    /// </remarks>
    public Task<CursorResponseViewDto> GetViewsByRecordType(GetViewsByRecordTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/record-types/{recordTypeId}/views"),
            [new TemplateParam("recordTypeId", request.RecordTypeId)],
            [new Param("cursor", request.Cursor), new Param("limit", request.Limit)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CursorResponseViewDto>(),
            GetViewsByRecordTypeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch View
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ViewDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchViewError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Partially update a view using PATCH (merge-patch semantics). Only provided fields will be updated; omitted fields remain unchanged.
    /// </remarks>
    public Task<ViewDto> PatchView(PatchViewRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/views/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ViewDto>(),
            PatchViewError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update View
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ViewDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateViewError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing view using PUT (full replacement). All fields not provided in the request will be set to null.
    /// </remarks>
    public Task<ViewDto> UpdateView(UpdateViewRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/views/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ViewDto>(),
            UpdateViewError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
