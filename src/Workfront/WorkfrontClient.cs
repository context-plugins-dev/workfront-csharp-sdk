using System.Net.Http;
using Workfront.Api;
using Workfront.Core;
using Workfront.Core.Configuration;
using Workfront.Core.Logging;
using Workfront.Core.Models;

namespace Workfront;

/// <summary>
/// This is Workfront Planning Service API documentation. Workfront Planning Service is responsible for creating and managing new workspace, field, record, record type objects across the Workfront application and Adobe DX infrastructure.
/// </summary>
public sealed class WorkfrontClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    public WorkfrontClient(HttpClient httpClient, WorkfrontClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var httpStatusPolicy = new HttpStatusPolicy([]);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "WorkfrontClient/1.0 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "1.0"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var resiliencePipelineFactory = new ResiliencePipelineFactory(options.Retry, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("WORKFRONT_LOG"),
            "WorkfrontClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                httpStatusPolicy,
                headersFactory,
                resiliencePipelineFactory,
                httpLogger,
                options.Hooks,
                responseContexts);
    }

    /// <summary>
    /// Field management. Per-record-type quotas: max 500 fields total; max 20 PARAGRAPH (long-text) fields; max 20 FORMULA fields; max 30 REFERENCE fields. Field display names must be unique within a record type and capped at 256 characters. Formula expressions: max 50,000 characters; lookup depth: max 5.
    /// </summary>
    public Fields Fields => field ??= new Fields(_rawClient, _server);

    /// <summary>
    /// Resource permissions, member management, and access requests.
    /// </summary>
    public Permissions Permissions => field ??= new Permissions(_rawClient, _server);

    /// <summary>
    /// Record Type Controller
    /// </summary>
    public RecordTypes RecordTypes => field ??= new RecordTypes(_rawClient, _server);

    /// <summary>
    /// Record Controller
    /// </summary>
    public Records Records => field ??= new Records(_rawClient, _server);

    /// <summary>
    /// View management. Limits: max 100 personal views per record type; max 255 characters for view name.
    /// </summary>
    public Views Views => field ??= new Views(_rawClient, _server);

    /// <summary>
    /// Workspace Controller
    /// </summary>
    public Workspaces Workspaces => field ??= new Workspaces(_rawClient, _server);
}
