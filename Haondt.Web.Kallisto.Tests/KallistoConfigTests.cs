using AngleSharp.Html.Parser;
using FluentAssertions;
using Haondt.Testing.Attributes;
using Haondt.Web.Core.Services;
using Haondt.Web.Kallisto.Components;
using Haondt.Web.Kallisto.Services;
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

        [Theory, ServiceData]
        public async Task WillRenderGroups([Inject] IComponentStringRenderer renderer)
        {
            var result = await renderer.RenderComponentAsync(new KallistoConfig
            {
                ConfigurationOptions = new()
                {
                    Progressive = new KallistoProgressiveLoadingOptions(),
                    Icon = new KallistoIconOptions()
                }
            });

            var document = await new HtmlParser().ParseDocumentAsync(result);
            var meta = document.Head!.Children.Should().ContainSingle().Subject;
            meta.LocalName.Should().Be("meta");
            meta.Attributes.Should().Contain(a => a.Name == "data-k-progressive")
                .Which.Value.Should().Be("");
            meta.Attributes.Should().Contain(a => a.Name == "data-k-icon")
                .Which.Value.Should().Be("");
        }


        [Theory, ServiceData]
        public async Task WillRenderOptions([Inject] IComponentStringRenderer renderer)
        {
            var result = await renderer.RenderComponentAsync(new KallistoConfig
            {
                ConfigurationOptions = new()
                {
                    Progressive = new KallistoProgressiveLoadingOptions
                    {
                        MinBlockLimit = "100ms",
                        UnreadyStyle = UnreadyStyle.ContentVisibility
                    },
                    Icon = new KallistoIconOptions
                    {
                        NamedBases = new(new()
                        {
                            ["si"] = "simpleicons.com",
                            ["fa"] = "fontawesome.com"
                        })
                    }
                }
            });

            var document = await new HtmlParser().ParseDocumentAsync(result);
            var meta = document.Head!.Children.Should().ContainSingle().Subject;
            meta.LocalName.Should().Be("meta");
            meta.Attributes.Should().Contain(a => a.Name == "data-k-progressive")
                .Which.Value.Split(' ').Should().Contain("minblocklimit=100ms", "unreadystyle=content-visibility");

            meta.Attributes.Should().Contain(a => a.Name == "data-k-icon")
                .Which.Value.Split(' ').Should().Contain("namedbases:si=simpleicons.com", "namedbases:fa=fontawesome.com");
        }
    }
}
