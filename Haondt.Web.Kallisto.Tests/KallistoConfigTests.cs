using AngleSharp.Html.Parser;
using FluentAssertions;
using Haondt.Testing.Attributes;
using Haondt.Web.Core.Services;
using Haondt.Web.Kallisto.Components;
using Haondt.Web.Kallisto.Tests.Fixtures;
using Microsoft.AspNetCore.Components.Web;
namespace Haondt.Web.Kallisto.Tests
{
    public class KallistoConfigTests : IClassFixture<ServiceFixture<ServiceConfigurator>>
    {
        [Theory, ServiceData]
        public async Task WillRenderEmptyConfig([Inject] IComponentStringRenderer renderer)
        {
            var result = await renderer.RenderComponentAsync(new KallistoConfig
            {
                ConfigurationOptions = new()
            });

            var document = await new HtmlParser().ParseDocumentAsync(result);
            var meta = document.Head!.Children.Should().ContainSingle().Subject;
            meta.LocalName.Should().Be("meta");
            meta.Attributes.Should().ContainSingle().Which
                .Should().BeEquivalentTo(new { Name = "name", Value = "kallisto-config" });
        }
    }
}
