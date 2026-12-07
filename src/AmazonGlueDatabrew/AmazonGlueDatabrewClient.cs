using System.Net.Http;
using AmazonGlueDatabrew.Api;
using AmazonGlueDatabrew.Core;
using AmazonGlueDatabrew.Core.Configuration;
using AmazonGlueDatabrew.Core.Logging;
using AmazonGlueDatabrew.Core.Models;

namespace AmazonGlueDatabrew;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Glue DataBrew. 5 operation(s).
/// </summary>
public sealed class AmazonGlueDatabrewClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonGlueDatabrewClient(HttpClient httpClient, AmazonGlueDatabrewClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonGlueDatabrewClient/2017-07-25 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2017-07-25"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_GLUE_DATABREW_LOG"),
            "AmazonGlueDatabrewClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Datasets Datasets => field ??= new Datasets(_rawClient, _server, _auth);

    public Jobs Jobs => field ??= new Jobs(_rawClient, _server, _auth);

    public ProfileJobs ProfileJobs => field ??= new ProfileJobs(_rawClient, _server, _auth);

    public Projects Projects => field ??= new Projects(_rawClient, _server, _auth);

    public RecipeJobs RecipeJobs => field ??= new RecipeJobs(_rawClient, _server, _auth);

    public Recipes Recipes => field ??= new Recipes(_rawClient, _server, _auth);

    public Recipeversions Recipeversions => field ??= new Recipeversions(_rawClient, _server, _auth);

    public Rulesets Rulesets => field ??= new Rulesets(_rawClient, _server, _auth);

    public Schedules Schedules => field ??= new Schedules(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);
}
