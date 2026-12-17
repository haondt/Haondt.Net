using Haondt.Web.Core.Services;

namespace Haondt.Web.Core.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddHaondtWebCore(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddSingleton<IExceptionActionResultFactory, ExceptionActionResultFactory>();
            return services;
        }
    }
}
