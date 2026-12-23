using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json.Serialization;
using Haondt.Core.Models;
using Haondt.Web.Core.Models;
using Haondt.Web.Kallisto.Attributes;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
namespace Haondt.Web.Kallisto.Components
{
    public class KallistoComponent : ComponentBase
    {
        [Parameter]
        public RenderFragment? ChildContent { get; set; }

        [Parameter, RootAttribute]
        public ClassContainer? Class { get; set; }

        [Parameter(CaptureUnmatchedValues = true)]
        public Dictionary<string, object>? AdditionalAttributes { get; set; }

        protected Dictionary<string, object> _rootAttributes { get; } = [];

        private static readonly ConcurrentDictionary<Type, PropertyInfo[]> _rootAttributeProperties = new();

        private Result<object> FormatAttributeValue(object? value) => value switch
        {
            null => new(),
            bool boolValue => boolValue ? new("") : new(),
            Enum enumValue => new(StringFormatter.PascalToKebabCase(enumValue.ToString())),
            ClassContainer classContainerValue => new(classContainerValue.ToString()),
            Duration durationValue => new(durationValue.ToString()),
            _ => new(value)
        };

        protected override void OnInitialized()
        {

            foreach (var prop in _rootAttributeProperties.GetOrAdd(
                GetType(),
                t => t
                    .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.GetCustomAttribute<RootAttributeAttribute>() is not null)
                    .ToArray()))
            {
                if (FormatAttributeValue(prop.GetValue(this)).TryGetValue(out var formatted))
                    _rootAttributes[prop.Name.ToLowerInvariant()] = formatted;
            }

            if (AdditionalAttributes?.Count > 0)
                foreach (var (k, v) in AdditionalAttributes)
                {
                    if (FormatAttributeValue(v).TryGetValue(out var formatted))
                        _rootAttributes[StringFormatter.PascalToKebabCase(k)] = formatted;
                }
        }

        private static readonly ConcurrentDictionary<Type, string> _tagNames = [];
        protected string TagName => _tagNames.GetOrAdd(GetType(), t => StringFormatter.PascalToKebabCase(t.Name));

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenElement(0, TagName);
            builder.AddMultipleAttributes(1, _rootAttributes);
            builder.AddContent(2, ChildContent);
            builder.CloseElement();
        }
    }
}
