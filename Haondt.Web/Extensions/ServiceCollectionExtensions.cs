using Haondt.Web.Core.Extensions;
using Haondt.Web.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Haondt.Web.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddHaondtWeb(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHaondtWebCore();

            services.AddSingleton<IComponentFactory, ComponentFactory>();

            return services;
        }

        public static IServiceCollection AddFileExtensionContentType(this IServiceCollection services, string extension, string type)
        {
            services.AddSingleton<IFileExtensionContentTypeDescriptor>(new FileExtensionContentTypeDescriptor(extension, type));
            return services;
        }
    }
}
