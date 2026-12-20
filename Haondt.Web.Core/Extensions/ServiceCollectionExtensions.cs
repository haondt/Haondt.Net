using Haondt.Web.Core.Services;
using Microsoft.AspNetCore.Components.Web;

namespace Haondt.Web.Core.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddHaondtWebCore(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddSingleton<IExceptionActionResultFactory, ExceptionActionResultFactory>();
            services.AddTransient<HtmlRenderer>();
            services.AddTransient<IComponentStringRenderer, ComponentStringRenderer>();

            return services;
        }
    }
}
