using AmazonGlueDatabrew.Core;
using AmazonGlueDatabrew.Core.Authentication;
using AmazonGlueDatabrew.Core.Authentication.ApiKey;

namespace AmazonGlueDatabrew;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonGlueDatabrewClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_GLUE_DATABREW_SIGV4"));
    }
}
