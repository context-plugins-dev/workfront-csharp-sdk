using Workfront.Core.Models;

namespace Workfront.Servers;

public class DefaultOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(() => new UrlTemplate(
            Production.BaseUrl,
            path,
            [TemplateParam.ForServer("customer-domain", Production.CustomerDomain)]));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://{customer-domain}/maestro/api";
        public string CustomerDomain { get; set; } = "customer-domainDefaultValue";
    }
}
