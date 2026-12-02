using LoadMonitor.Core.Drivers;
using LoadMonitor.Core.Index;
using LoadMonitor.Core.Models;
using LoadMonitor.Core.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.Data;
using OrchardCore.Data.Migration;
using OrchardCore.Modules;
using OrchardCore.Security.Permissions;

namespace LoadMonitor.Core;

public sealed class Startup : StartupBase
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddDataMigration<Migrations>();
        services.AddContentPart<AssetPart>().UseDisplayDriver<AssetPartDisplayDriver>();
        services.AddIndexProvider<LoadSampleIndexProvider>();
        services.AddScoped<LoadProfileImporter>();
        services.AddScoped<LoadReplayService>();
        services.AddScoped<IPermissionProvider, AssetPermissions>();
    }

    public override void Configure(IApplicationBuilder builder, IEndpointRouteBuilder routes, IServiceProvider serviceProvider)
    {
        routes.MapAreaControllerRoute(
            name: "Home",
            areaName: "LoadMonitor.Core",
            pattern: "assets",
            defaults: new { controller = "Home", action = "Index" }
        );
    }
}
