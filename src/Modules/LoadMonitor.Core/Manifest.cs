using OrchardCore.Modules.Manifest;

[assembly: Module(
    Name = "LoadMonitor.Core",
    Author = "Zakarias Keszthelyi",
    Version = "0.0.1",
    Description = "LoadMonitor.Core",
    Category = "Content Management",
    Dependencies = new[] { "OrchardCore.Taxonomies", "OrchardCore.Users", "OrchardCore.Roles", "OrchardCore.Recipes" }
)]
