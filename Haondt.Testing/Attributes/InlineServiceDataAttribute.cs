using System.Collections.Concurrent;
using System.Reflection;
using Haondt.Testing.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Xunit.Sdk;
using Xunit.v3;

namespace Haondt.Testing.Attributes
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public class InlineServiceDataAttribute : BeforeAfterTestAttribute, IDataAttribute
    {
        private readonly object?[] _values;
        private readonly bool _injectAll;

        public InlineServiceDataAttribute(params object?[] values) : this(false, values) { }

        private protected InlineServiceDataAttribute(bool injectAll, object?[] values)
        {
            _injectAll = injectAll;
            _values = values;
        }

        private const string ScopeTrait = "Haondt.Testing.Scope";
        private static readonly ConcurrentDictionary<string, List<IServiceScope>> _scopes = new();

        public bool UseScope { get; set; } = true;

        public string? Label => null;
        public string? Skip => null;
        public Type? SkipType => null;
        public string? SkipUnless => null;
        public string? SkipWhen => null;
        public bool? Explicit => null;
        public int? Timeout => null;
        public bool DisableParallelization => false;
        public string? TestDisplayName => null;
        public string[]? Traits => null;

        public bool SupportsDiscoveryEnumeration() => false;

        public ValueTask<IReadOnlyCollection<ITheoryDataRow>> GetData(MethodInfo testMethod, DisposalTracker disposalTracker)
        {
            var parameters = testMethod.GetParameters();
            var isInjected = parameters.Select(p => _injectAll || p.GetCustomAttribute<InjectAttribute>() != null).ToArray();
            var injectedCount = isInjected.Count(x => x);
            if (_values.Length != parameters.Length - injectedCount)
                throw new InvalidOperationException($"{testMethod.DeclaringType!.Name}.{testMethod.Name} has {parameters.Length - injectedCount} non-[Inject] parameters but {_values.Length} inline values were provided.");

            var fixture = injectedCount > 0 ? ServiceFixtureRegistry.Resolve() : null;
            var scopes = new List<IServiceScope>();
            var providers = new Dictionary<Type, IServiceProvider>();
            var arguments = new object?[parameters.Length];
            var nextValue = 0;

            try
            {
                for (var i = 0; i < parameters.Length; i++)
                {
                    if (!isInjected[i])
                    {
                        arguments[i] = _values[nextValue++];
                        continue;
                    }

                    var injectType = parameters[i].GetCustomAttribute<InjectAttribute>()?.GetType() ?? typeof(InjectAttribute);
                    if (!providers.TryGetValue(injectType, out var provider))
                    {
                        provider = fixture!.GetServiceProvider(injectType);
                        if (UseScope)
                        {
                            var scope = provider.CreateScope();
                            scopes.Add(scope);
                            provider = scope.ServiceProvider;
                        }
                        providers[injectType] = provider;
                    }
                    arguments[i] = provider.GetRequiredService(parameters[i].ParameterType);
                }
            }
            catch
            {
                foreach (var scope in scopes)
                    scope.Dispose();
                throw;
            }

            var row = new TheoryDataRow(arguments);
            if (scopes.Count > 0)
            {
                var id = Guid.NewGuid().ToString();
                _scopes[id] = scopes;
                row.Traits = new Dictionary<string, HashSet<string>> { [ScopeTrait] = [id] };
            }

            return new(new List<ITheoryDataRow> { row });
        }

        public override void After(MethodInfo methodUnderTest, IXunitTest test)
        {
            if (!test.Traits.TryGetValue(ScopeTrait, out var ids))
                return;

            foreach (var id in ids)
                if (_scopes.TryRemove(id, out var scopes))
                    foreach (var scope in scopes)
                        scope.Dispose();
        }
    }
}
