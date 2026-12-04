using System;
using System.Collections.Generic;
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
using Workfront.Requests.RecordTypes;

namespace Workfront.Api;

/// <summary>
/// Record Type Controller
/// </summary>
public sealed class RecordTypes
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal RecordTypes(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Create Record Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecordTypeDto2"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRecordTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new record type in a workspace. Subject to limits: max 100 record types per workspace.
    /// </remarks>
    public Task<RecordTypeDto2> CreateRecordType(CreateRecordTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/workspaces/{workspaceId}/record-types"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [new Param("sectionIndex", request.SectionIndex)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RecordTypeDto2>(),
            CreateRecordTypeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Permanently delete record type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteRecordTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a record type and all its associated data, fields, and records. This action is irreversible.
    /// </remarks>
    public Task DeleteRecordType(DeleteRecordTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/record-types/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteRecordTypeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Detach record type from workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DetachRecordTypeFromWorkspaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Remove a dynamic (global) record type usage from a workspace. The underlying global record type and its data are preserved; only the workspace association is removed.
    /// </remarks>
    public Task DetachRecordTypeFromWorkspace(DetachRecordTypeFromWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/workspaces/{workspaceId}/record-types/{recordTypeId}/detach"),
            [
                new TemplateParam("workspaceId", request.WorkspaceId),
                new TemplateParam("recordTypeId", request.RecordTypeId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DetachRecordTypeFromWorkspaceError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Global Record Types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CursorResponseRecordTypeDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetGlobalRecordTypesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a cursor-paginated list of global record types available to attach to a specific workspace.
    /// </remarks>
    public Task<CursorResponseRecordTypeDto> GetGlobalRecordTypes(GetGlobalRecordTypesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/workspaces/{workspaceId}/global-record-types"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [new Param("cursor", request.Cursor), new Param("limit", request.Limit)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CursorResponseRecordTypeDto>(),
            GetGlobalRecordTypesError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Record Type by ID
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecordTypeDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a specific record type by its ID along with optional attributes.
    /// </remarks>
    public Task<RecordTypeDto> GetRecordType(GetRecordTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/record-types/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("attributes", request.Attributes)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RecordTypeDto>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Record Types of specified Workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="RecordTypeDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of record types associated with a specified workspace. If a user has view access to workspaces, they gain visibility into all record types.
    /// </remarks>
    public Task<IReadOnlyList<RecordTypeDto>> GetRecordTypes(GetRecordTypesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/record-types"),
            [],
            [new Param("workspaceId", request.WorkspaceId), new Param("attributes", request.Attributes)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<RecordTypeDto>>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Record Types by Workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CursorResponseRecordTypeDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRecordTypesByWorkspaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a cursor-paginated list of record types for a specific workspace.
    /// </remarks>
    public Task<CursorResponseRecordTypeDto> GetRecordTypesByWorkspace(GetRecordTypesByWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/workspaces/{workspaceId}/record-types"),
            [new TemplateParam("workspaceId", request.WorkspaceId)],
            [new Param("cursor", request.Cursor), new Param("limit", request.Limit)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CursorResponseRecordTypeDto>(),
            GetRecordTypesByWorkspaceError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Record Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecordTypeDto2"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV2RecordTypesByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a record type by its ID.
    /// </remarks>
    public Task<RecordTypeDto2> GetV2RecordTypesById(GetV2RecordTypesByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/record-types/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("scopeWorkspaceId", request.ScopeWorkspaceId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RecordTypeDto2>(),
            GetV2RecordTypesByIdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch Record Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecordTypeDto2"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchRecordTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Partially update a record type using PATCH (merge-patch semantics). Only provided fields will be updated; omitted fields remain unchanged.
    /// </remarks>
    public Task<RecordTypeDto2> PatchRecordType(PatchRecordTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/record-types/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("scopeWorkspaceId", request.ScopeWorkspaceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RecordTypeDto2>(),
            PatchRecordTypeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Record Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RecordTypeDto2"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRecordTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing record type using PUT (full replacement). All fields not provided in the request will be set to null.
    /// </remarks>
    public Task<RecordTypeDto2> UpdateRecordType(UpdateRecordTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/record-types/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("scopeWorkspaceId", request.ScopeWorkspaceId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RecordTypeDto2>(),
            UpdateRecordTypeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
