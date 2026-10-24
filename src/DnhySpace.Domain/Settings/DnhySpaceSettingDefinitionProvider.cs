using Volo.Abp.Settings;

namespace DnhySpace.Settings;

public class DnhySpaceSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(DnhySpaceSettings.MySetting1));
    }
}
