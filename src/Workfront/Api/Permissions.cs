using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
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
using Workfront.Requests.Permissions;

namespace Workfront.Api;

/// <summary>
/// Resource permissions, member management, and access requests.
/// </summary>
public sealed class Permissions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Permissions(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Request access to a resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAccessRequestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates or updates an access request for the current user on the given resource.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> CreateAccessRequest(CreateAccessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/permissions/{resourceType}/{resourceId}/requests"),
            [
                new TemplateParam("resourceType", request.ResourceType),
                new TemplateParam("resourceId", request.ResourceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CreateAccessRequestError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dismiss access requests
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAccessRequestsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Dismisses the specified access requests by ID. Requires MANAGE permission.
    /// </remarks>
    public Task DeleteAccessRequests(DeleteAccessRequestsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/permissions/{resourceType}/{resourceId}/requests"),
            [
                new TemplateParam("resourceType", request.ResourceType),
                new TemplateParam("resourceId", request.ResourceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            DeleteAccessRequestsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List pending access requests for a resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="AccessRequestDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccessRequestsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all pending access requests for the given resource. Requires MANAGE permission.
    /// </remarks>
    public Task<IReadOnlyList<AccessRequestDto>> GetAccessRequests(GetAccessRequestsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/permissions/{resourceType}/{resourceId}/requests"),
            [
                new TemplateParam("resourceType", request.ResourceType),
                new TemplateParam("resourceId", request.ResourceId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<AccessRequestDto>>(),
            GetAccessRequestsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get inheritance setting for a record-type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InheritanceDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetInheritanceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns whether workspace members inherit their workspace-level access on the record type. Only valid for record-types.
    /// </remarks>
    public Task<InheritanceDto> GetInheritance(GetInheritanceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/permissions/{resourceType}/{resourceId}/inheritance"),
            [
                new TemplateParam("resourceType", request.ResourceType),
                new TemplateParam("resourceId", request.ResourceId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<InheritanceDto>(),
            GetInheritanceError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all members and their roles for a resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="MemberPermissionDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMembersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all subjects (users, groups, teams) that have an explicit sharing relation on the resource. Requires MANAGE permission.
    /// </remarks>
    public Task<IReadOnlyList<MemberPermissionDto>> GetMembers(GetMembersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/permissions/{resourceType}/{resourceId}/members"),
            [
                new TemplateParam("resourceType", request.ResourceType),
                new TemplateParam("resourceId", request.ResourceId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<MemberPermissionDto>>(),
            GetMembersError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get current user's effective permissions on a resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PermissionDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMyPermissionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the current user's effective canView, canEdit, canDelete, and canAdd flags for the given resource.
    /// </remarks>
    public Task<PermissionDto> GetMyPermissions(GetMyPermissionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/permissions/{resourceType}/{resourceId}"),
            [
                new TemplateParam("resourceType", request.ResourceType),
                new TemplateParam("resourceId", request.ResourceId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PermissionDto>(),
            GetMyPermissionsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Bulk grant, update, or revoke member permissions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateMembersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Grants new roles, changes existing roles, or revokes access for the provided subjects. Requires MANAGE permission.
    /// </remarks>
    public Task UpdateMembers(UpdateMembersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v2/permissions/{resourceType}/{resourceId}/members"),
            [
                new TemplateParam("resourceType", request.ResourceType),
                new TemplateParam("resourceId", request.ResourceId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            UpdateMembersError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
