using Xunit;

namespace Haondt.Testing.Fixtures
{
    public enum ServiceFixtureScope
    {
        Class,
        Collection
    }

    public readonly record struct ServiceFixtureKey(ServiceFixtureScope Scope, string Name)
    {
        public static ServiceFixtureKey FromCurrent() => TestContext.Current.TestClass != null ? FromCurrentClass() : FromCurrentCollection();
        public static ServiceFixtureKey FromCurrentClass() => new ServiceFixtureKey(ServiceFixtureScope.Class, TestContext.Current.TestClass!.TestClassName);
        public static ServiceFixtureKey FromCurrentCollection() => new ServiceFixtureKey(ServiceFixtureScope.Collection, TestContext.Current.TestCollection!.TestCollectionDisplayName);
    }
}
