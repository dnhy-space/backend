using System;
using System.Collections.Generic;
using System.Text;
using DnhySpace.Localization;
using Volo.Abp.Application.Services;

namespace DnhySpace;

/* Inherit your application services from this class.
 */
public abstract class DnhySpaceAppService : ApplicationService
{
    protected DnhySpaceAppService()
    {
        LocalizationResource = typeof(DnhySpaceResource);
    }
}
