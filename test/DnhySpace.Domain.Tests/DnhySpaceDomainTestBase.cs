using Volo.Abp.Modularity;

namespace DnhySpace;

/* Inherit from this class for your domain layer tests. */
public abstract class DnhySpaceDomainTestBase<TStartupModule> : DnhySpaceTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
