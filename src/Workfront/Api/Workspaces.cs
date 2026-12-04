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
using Workfront.Requests.Workspaces;

namespace Workfront.Api;

/// <summary>
/// Workspace Controller
/// </summary>
public sealed class Workspaces
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Workspaces(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Create Workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkspaceBaseDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateWorkspaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new workspace.
    /// </remarks>
    public Task<WorkspaceBaseDto> CreateWorkspace(CreateWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/workspaces"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WorkspaceBaseDto>(),
            CreateWorkspaceError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteWorkspaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a workspace by its ID.
    /// </remarks>
    public Task DeleteWorkspace(DeleteWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/workspaces/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteWorkspaceError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get All Workspaces
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CursorResponseWorkspaceDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV2WorkspacesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a cursor-paginated list of all workspaces.
    /// </remarks>
    public Task<CursorResponseWorkspaceDto> GetV2Workspaces(GetV2WorkspacesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/workspaces"),
            [],
            [new Param("cursor", request.Cursor), new Param("limit", request.Limit)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CursorResponseWorkspaceDto>(),
            GetV2WorkspacesError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkspaceBaseDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV2WorkspacesByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a workspace by its ID.
    /// </remarks>
    public Task<WorkspaceBaseDto> GetV2WorkspacesById(GetV2WorkspacesByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/workspaces/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WorkspaceBaseDto>(),
            GetV2WorkspacesByIdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkspaceDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a workspace by its ID along with optional attributes.
    /// </remarks>
    public Task<WorkspaceDto> GetWorkspace(GetWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/workspaces/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("attributes", request.Attributes)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WorkspaceDto>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get All Workspaces
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkspaceListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of all workspaces along with optional attributes.
    /// </remarks>
    public Task<WorkspaceListDto> GetWorkspaces(GetWorkspacesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/workspaces"),
            [],
            [new Param("attributes", request.Attributes)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WorkspaceListDto>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch Workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkspaceBaseDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchWorkspaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Partially update a workspace using PATCH (merge-patch semantics). Only provided fields will be updated; omitted fields remain unchanged.
    /// </remarks>
    public Task<WorkspaceBaseDto> PatchWorkspace(PatchWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/workspaces/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WorkspaceBaseDto>(),
            PatchWorkspaceError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Workspace
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkspaceBaseDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateWorkspaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing workspace using PUT (full replacement). All fields not provided in the request will be set to null.
    /// </remarks>
    public Task<WorkspaceBaseDto> UpdateWorkspace(UpdateWorkspaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/workspaces/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<WorkspaceBaseDto>(),
            UpdateWorkspaceError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
