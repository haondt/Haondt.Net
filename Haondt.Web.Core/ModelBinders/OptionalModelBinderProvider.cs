using Haondt.Core.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Haondt.Web.Core.ModelBinders
{
    public class OptionalModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder? GetBinder(ModelBinderProviderContext context) => Optional.IsOptional(context.Metadata.ModelType) ? new OptionalModelBinder() : null;
    }
}
