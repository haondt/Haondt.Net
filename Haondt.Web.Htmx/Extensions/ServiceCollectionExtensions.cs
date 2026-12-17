using Haondt.Web.Core.Extensions;
using Haondt.Web.Extensions;
using Haondt.Web.Htmx.Services;
using Haondt.Web.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Haondt.Web.Htmx.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddHaondtWebHtmx(this IServiceCollection services, IConfiguration configuration, Action<HtmxOptions> configureOptions)
        {

            var options = new HtmxOptions();
            configureOptions(options);

            services.Configure<HtmxOptions>(configureOptions);

            services.AddFileExtensionContentType("._hs", "text/hyperscript");

            if (options.HtmxScriptUri.TryGetValue(out var htmxScriptUri))
                services.AddScoped<IHeadEntryDescriptor>(_ => new ScriptDescriptor
                {
                    Uri = htmxScriptUri
                });
            if (options.HyperscriptScriptUri.TryGetValue(out var hyperscriptScriptUri))
                services.AddScoped<IHeadEntryDescriptor>(_ => new ScriptDescriptor
                {
                    Uri = hyperscriptScriptUri
                });


            services.AddSingleton<IComponentFactory, HtmxComponentFactory>();

            return services;
        }

        public static IServiceCollection AddHaondtWebHtmx(this IServiceCollection services, IConfiguration configuration)
        {
            return services.AddHaondtWebHtmx(configuration, _ => { });
        }
    }
}
