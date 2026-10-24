using Microsoft.Extensions.Localization;
using DnhySpace.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace DnhySpace;

[Dependency(ReplaceServices = true)]
public class DnhySpaceBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<DnhySpaceResource> _localizer;

    public DnhySpaceBrandingProvider(IStringLocalizer<DnhySpaceResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
