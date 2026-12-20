
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Haondt.Web.Kallisto.Tests.Fixtures
{
    public class ServiceFixtureBuilder : IServiceFixtureBuilder
    {
        public IServiceCollection Services { get; } = new ServiceCollection();
        public ConfigurationManager Configuration { get; } = new();
    }
}
