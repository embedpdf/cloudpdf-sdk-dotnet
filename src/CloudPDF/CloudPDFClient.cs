using CloudPDF.Core;

namespace CloudPDF;

public partial class CloudPDFClient : ICloudPDFClient
{
    private readonly RawClient _client;

    public CloudPDFClient(string token, ClientOptions? clientOptions = null)
    {
        clientOptions ??= new ClientOptions();
        var platformHeaders = new Headers(
            new Dictionary<string, string>()
            {
                { "X-Fern-Language", "C#" },
                { "X-Fern-SDK-Name", "CloudPDF" },
                { "X-Fern-SDK-Version", Version.Current },
            }
        );
        if (clientOptions.EmbedPdfVersion != null)
        {
            platformHeaders["EmbedPDF-Version"] = clientOptions.EmbedPdfVersion;
        }
        foreach (var header in platformHeaders)
        {
            if (!clientOptions.Headers.ContainsKey(header.Key))
            {
                clientOptions.Headers[header.Key] = header.Value;
            }
        }
        var clientOptionsWithAuth = clientOptions.Clone();
        var authHeaders = new Headers(
            new Dictionary<string, string>()
            {
                { "Authorization", $"Bearer {token}" },
                { "EmbedPDF-Version", "3.10" },
            }
        );
        foreach (var header in authHeaders)
        {
            clientOptionsWithAuth.Headers[header.Key] = header.Value;
        }
        _client = new RawClient(clientOptionsWithAuth);
        Deployment = new DeploymentClient(_client);
        Doc = new DocClient(_client);
        Grants = new GrantsClient(_client);
        Tenants = new TenantsClient(_client);
        Documents = new DocumentsClient(_client);
        Folders = new FoldersClient(_client);
        Tokens = new TokensClient(_client);
    }

    public IDeploymentClient Deployment { get; }

    public IDocClient Doc { get; }

    public IGrantsClient Grants { get; }

    public ITenantsClient Tenants { get; }

    public IDocumentsClient Documents { get; }

    public IFoldersClient Folders { get; }

    public ITokensClient Tokens { get; }
}
