using System.Collections.Concurrent;
using Haondt.Web.Kallisto.Tests.Fixtures;
using Xunit;

namespace Haondt.Testing.Fixtures
{
    internal sealed class DisposableAction(Action action) : IDisposable
    {
        private Action? _action = action;

        public void Dispose() => Interlocked.Exchange(ref _action, null)?.Invoke();
    }


    public static class ServiceFixtureRegistry
    {
        private static readonly ConcurrentDictionary<ServiceFixtureKey, IServiceFixture> _fixtures = new();

        public static IDisposable Register(IServiceFixture fixture)
        {
            var key = ServiceFixtureKey.FromCurrent();
            if (!_fixtures.TryAdd(key, fixture))
                throw new InvalidOperationException($"More than one {nameof(IServiceFixture)} is registered for {key.Name}.");
            return new DisposableAction(() => _fixtures.TryRemove(new KeyValuePair<ServiceFixtureKey, IServiceFixture>(key, fixture)));
        }

        public static IServiceFixture Resolve()
        {
            if (_fixtures.TryGetValue(ServiceFixtureKey.FromCurrentClass(), out var classFixture))
                return classFixture;

            if (_fixtures.TryGetValue(ServiceFixtureKey.FromCurrentCollection(), out var collectionFixture))
                return collectionFixture;

            throw new InvalidOperationException($"No IServiceFixture found for {TestContext.Current.TestClass!.TestClassName}.");
        }
    }
}
