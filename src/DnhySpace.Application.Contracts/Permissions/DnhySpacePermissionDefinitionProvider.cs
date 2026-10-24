using DnhySpace.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace DnhySpace.Permissions;

public class DnhySpacePermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var group = context.AddGroup(DnhySpacePermissions.GroupName, L("Permission:DnhySpace"));
        group.AddPermission(DnhySpacePermissions.Owner, L("Permission:Owner"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<DnhySpaceResource>(name);
    }
}
