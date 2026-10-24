using DnhySpace.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace DnhySpace.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class DnhySpaceController : AbpControllerBase
{
    protected DnhySpaceController()
    {
        LocalizationResource = typeof(DnhySpaceResource);
    }
}
