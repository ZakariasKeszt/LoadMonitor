using OrchardCore.Modules.Manifest;

[assembly: Module(
    Name = "LoadMonitor.Core",
    Author = "Zakarias Keszthelyi",
    Version = "0.0.1",
    Description = "Asset load monitoring: asset type, replayed load profiles, category filter and operator role.",
    Category = "Content Management",
    Dependencies = new[] { "OrchardCore.Contents", "OrchardCore.Title", "OrchardCore.Taxonomies", "OrchardCore.Users", "OrchardCore.Roles", "OrchardCore.Recipes" }
)]
