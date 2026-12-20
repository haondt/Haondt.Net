using Haondt.Web.Core.Models;
using Haondt.Web.Extensions;
using Haondt.Web.Kallisto.Models;
using Haondt.Web.Kallisto.Services;
using Haondt.Web.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Haondt.Web.Kallisto.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection UseKallisto(this IServiceCollection services, IConfiguration configuration, Action<KallistoOptions> configureOptions)
        {

            var options = new KallistoOptions();
            configureOptions(options);

            services.Configure<KallistoOptions>(configureOptions);

            services.AddFileExtensionContentType("._hs", "text/hyperscript");

            if (options.Options.TryGetValue(out var configurationOptions))
            {
                var metaDescriptor = configurationOptions.ToMetaDescriptor();
                services.AddScoped<IHeadEntryDescriptor>(_ => metaDescriptor);
            }
            services.AddScoped<IHeadEntryDescriptor>(_ => new StyleSheetDescriptor
            {
                Uri = options.KallistoScriptUriBase + KallistoStylesheets.Kallisto
            });
            if (options.Theme.TryGetValue(out var theme))
                services.AddScoped<IHeadEntryDescriptor>(_ => new StyleSheetDescriptor
                {
                    Uri = options.KallistoScriptUriBase + KallistoStylesheets.Theme(theme)
                });
            foreach (var stylesheet in options.AdditionalStylesheets)
                services.AddScoped<IHeadEntryDescriptor>(_ => new StyleSheetDescriptor
                {
                    Uri = options.KallistoScriptUriBase + stylesheet
                });
            services.AddScoped<IHeadEntryDescriptor>(_ => new ScriptDescriptor
            {
                Uri = options.KallistoScriptUriBase + "kallisto.min.js"
            });

            return services;
        }

        public static IServiceCollection UseKallisto(this IServiceCollection services, IConfiguration configuration)
        {
            return services.UseKallisto(configuration, _ => { });
        }
    }
}
