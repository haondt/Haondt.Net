using Haondt.Core.Models;

namespace Haondt.Web.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class RenderDocumentAttribute : Attribute
    {
        public string? Title { get; set; }
    }
}
