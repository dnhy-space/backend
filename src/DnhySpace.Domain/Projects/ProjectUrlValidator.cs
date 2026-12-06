using System;
using Volo.Abp;

namespace DnhySpace.Projects;

internal static class ProjectUrlValidator
{
    public static void Validate(string value)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new BusinessException(DnhySpaceDomainErrorCodes.InvalidProjectUrl);
        }
    }
}
