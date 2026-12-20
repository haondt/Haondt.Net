using System.Text;
using System.Web;
using Haondt.Core.Extensions;
using Haondt.Core.Models;

namespace Haondt.Web.Services
{
    public class MetaDescriptor : IHeadEntryDescriptor
    {
        public required string Name { get; set; }
        public Optional<string> Content { get; set; }
        public Optional<Dictionary<string, string>> AdditionalAttributes { get; set; }
        public string Render()
        {
            var attributes = AdditionalAttributes.Map(a => a.ToDictionary(kvp => kvp.Key, kvp => kvp.Value)).Or([]);

            attributes["name"] = Name;
            if (Content.TryGetValue(out var content))
                attributes["content"] = HttpUtility.HtmlEncode(content);
            return attributes.Aggregate(new StringBuilder("<meta "),
                (sb, kvp) => sb.Append($"{kvp.Key}=\"{kvp.Value}\""))
                .Append(">")
                .ToString();
        }
    }
}
