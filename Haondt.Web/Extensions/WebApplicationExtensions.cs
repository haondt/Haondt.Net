using Haondt.Web.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.DependencyInjection;

namespace Haondt.Web.Extensions
{
    public static class WebApplicationExtensions
    {
        public static WebApplication UseHaondtWeb(this WebApplication app)
        {
            var descriptors = app.Services.GetRequiredService<IEnumerable<IFileExtensionContentTypeDescriptor>>();
            var contentTypeProvider = new FileExtensionContentTypeProvider();
            foreach (var descriptor in descriptors)
                contentTypeProvider.Mappings[descriptor.Extension] = descriptor.Type;
            app.UseStaticFiles(new StaticFileOptions
            {
                RequestPath = "/static",
                ContentTypeProvider = contentTypeProvider
            });
            return app;
        }
    }
}
