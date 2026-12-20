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
        public static IServiceCollection UseHtmx(this IServiceCollection services, IConfiguration configuration, Action<HtmxOptions> configureOptions)
        {

            var options = new HtmxOptions();
            configureOptions(options);

            services.Configure<HtmxOptions>(configureOptions);

            services.AddFileExtensionContentType("._hs", "text/hyperscript");

            services.AddScoped<IHeadEntryDescriptor>(_ => new ScriptDescriptor
            {
                Uri = options.HtmxScriptUri
            });
            services.AddScoped<IHeadEntryDescriptor>(_ => new ScriptDescriptor
            {
                Uri = options.HyperscriptScriptUri
            });


            services.AddSingleton<IComponentMiddleware, HtmxComponentMiddleware>();

            return services;
        }

        public static IServiceCollection UseHtmx(this IServiceCollection services, IConfiguration configuration)
        {
            return services.UseHtmx(configuration, _ => { });
        }
    }
}
