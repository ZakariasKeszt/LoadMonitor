using OrchardCore.Security.Permissions;

namespace LoadMonitor.Core;

internal class AssetPermissions : IPermissionProvider
{
    public static readonly Permission ViewAssets = new("ViewAssets", "View the asset overview");
    private readonly IEnumerable<Permission> _allPermissions = [ViewAssets];

    public Task<IEnumerable<Permission>> GetPermissionsAsync() => Task.FromResult(_allPermissions);

    public IEnumerable<PermissionStereotype> GetDefaultStereotypes() =>
    [
        new PermissionStereotype { Name = "Administrator", Permissions = _allPermissions },
    ];
}
