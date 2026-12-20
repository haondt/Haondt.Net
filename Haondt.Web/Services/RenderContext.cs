using Haondt.Core.Models;
using Haondt.Web.Core.Attributes;
using Haondt.Web.Core.Http;
using Microsoft.AspNetCore.Components;

namespace Haondt.Web.Services
{
    public record RenderContext
    {
        public required IRequestData Request { get; init; }
        public required IResponseData Response { get; init; }
        public required Optional<RenderDocumentAttribute> RenderDocumentAttribute { get; init; }
        public required bool ShouldEmbedComponentIntoDocument { get; set; }
        public required Func<IComponent, IComponent> EmbedComponentIntoDocument { get; set; }
    }
}
