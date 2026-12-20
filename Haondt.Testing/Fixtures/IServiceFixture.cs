namespace Haondt.Web.Kallisto.Tests.Fixtures
{
    public interface IServiceFixture
    {
        IServiceProvider ServiceProvider { get; }
        IServiceProvider GetServiceProvider(Type injectAttributeType);
    }
}
