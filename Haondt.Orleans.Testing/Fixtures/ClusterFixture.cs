using Haondt.Orleans.Testing.Attributes;
using Haondt.Testing.Attributes;
using Haondt.Testing.Fixtures;
using Haondt.Web.Kallisto.Tests.Fixtures;
using Orleans.TestingHost;

namespace Haondt.Orleans.Testing.Fixtures
{
    public abstract class ClusterFixtureBase : IServiceFixture, IDisposable
    {
        private readonly IDisposable _registration;

        public TestCluster Cluster { get; }
        public IServiceProvider ServiceProvider => Cluster.ServiceProvider;

        protected ClusterFixtureBase(TestClusterBuilder builder)
        {
            _registration = ServiceFixtureRegistry.Register(this);
            Cluster = builder.Build();
            Cluster.Deploy();
        }

        public IServiceProvider GetServiceProvider(Type injectAttributeType)
        {
            if (injectAttributeType == typeof(InjectFromSiloAttribute))
                return ((InProcessSiloHandle)Cluster.Primary).SiloHost.Services;
            if (injectAttributeType == typeof(InjectFromClientAttribute))
                return Cluster.ServiceProvider;
            throw new NotSupportedException($"{GetType().Name} does not support {injectAttributeType.Name}.");
        }

        public void Dispose()
        {
            _registration.Dispose();
            Cluster.StopAllSilos();
        }
    }

    public sealed class ClusterFixture<TSiloConfigurator, TClusterConfigurator>()
        : ClusterFixtureBase(new TestClusterBuilder(1)
            .AddSiloBuilderConfigurator<TSiloConfigurator>()
            .AddClientBuilderConfigurator<TClusterConfigurator>())
        where TSiloConfigurator : ISiloConfigurator, new()
        where TClusterConfigurator : IClientBuilderConfigurator, new()
    {
    }

    public sealed class ClusterFixture<TSiloConfigurator>()
        : ClusterFixtureBase(new TestClusterBuilder(1)
            .AddSiloBuilderConfigurator<TSiloConfigurator>())
        where TSiloConfigurator : ISiloConfigurator, new()
    {
    }
}
