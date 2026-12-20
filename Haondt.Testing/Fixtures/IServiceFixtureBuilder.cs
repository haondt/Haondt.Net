
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Haondt.Web.Kallisto.Tests.Fixtures
{
    public interface IServiceFixtureBuilder
    {
        IServiceCollection Services { get; }
        ConfigurationManager Configuration { get; }
    }
}

