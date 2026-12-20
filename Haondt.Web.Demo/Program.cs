using Haondt.Web.Core.Middleware;
using Haondt.Web.Demo.UI.Extensions;
using Haondt.Web.Extensions;
using Haondt.Web.Htmx.Extensions;
using Haondt.Web.Kallisto.Extensions;
using Haondt.Web.Kallisto.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Configuration.AddEnvironmentVariables();

builder.Services
    .AddHaondtWeb(builder.Configuration)
    .UseHtmx(builder.Configuration)
    .UseKallisto(builder.Configuration, o =>
    {
        o.Theme = KallistoTheme.Hex;
        o.AdditionalStylesheets = [KallistoStylesheets.Extras];
    })
    .AddHaondtWebDemoUI();

builder.Services.AddMvc();
builder.Services.AddServerSideBlazor();

var app = builder.Build();

app.MapControllers();
app.UseMiddleware<ExceptionHandlerMiddleware>();

app.UseHaondtWeb();

app.Run();
