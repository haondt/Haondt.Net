using Haondt.Testing.Fixtures;
using Haondt.Web.Extensions;
using Haondt.Web.Kallisto.Tests.Fixtures;

namespace Haondt.Web.Kallisto.Tests
{
    public class ServiceConfigurator : IServiceConfigurator
    {
        public void Configure(IServiceFixtureBuilder builder)
        {
            builder.Services.AddHaondtWeb(builder.Configuration);
        }
    }
}
