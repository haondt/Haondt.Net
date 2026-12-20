using Haondt.Testing.Attributes;
using Haondt.Testing.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Haondt.Web.Kallisto.Tests.Fixtures
{
    public sealed class ServiceFixture<TServiceConfigurator> : IServiceFixture, IAsyncLifetime, IDisposable where TServiceConfigurator : IServiceConfigurator, new()
    {
        public IServiceProvider ServiceProvider => _serviceProvider;
        private readonly ServiceProvider _serviceProvider;
        private readonly IDisposable _registration;

        public ServiceFixture()
        {
            _registration = ServiceFixtureRegistry.Register(this);

            var builder = new ServiceFixtureBuilder();
            AddDefaultServices(builder);

            var configurator = new TServiceConfigurator();
            configurator.Configure(builder);
            _serviceProvider = builder.Services.BuildServiceProvider(new ServiceProviderOptions()
            {
                ValidateScopes = true,
                ValidateOnBuild = true
            });
        }

        public static void AddDefaultServices(ServiceFixtureBuilder builder)
        {
            builder.Services.AddLogging(logging =>
            {
                logging.AddConfiguration(builder.Configuration.GetSection("Logging"));
                logging.AddSimpleConsole();
                logging.Configure(options =>
                {
                    options.ActivityTrackingOptions = ActivityTrackingOptions.SpanId | ActivityTrackingOptions.TraceId | ActivityTrackingOptions.ParentId;
                });
            });
        }

        public IServiceProvider GetServiceProvider(Type injectAttributeType)
            => injectAttributeType == typeof(InjectAttribute)
                ? _serviceProvider
                : throw new NotSupportedException($"{GetType().Name} does not support {injectAttributeType.Name}.");

        public ValueTask InitializeAsync() => ValueTask.CompletedTask;

        public ValueTask DisposeAsync()
        {
            _registration.Dispose();
            return _serviceProvider.DisposeAsync();
        }

        public void Dispose()
        {
            _registration.Dispose();
            _serviceProvider.Dispose();
        }
    }
}
