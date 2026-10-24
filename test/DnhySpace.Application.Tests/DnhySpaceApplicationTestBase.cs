using Volo.Abp.Modularity;

namespace DnhySpace;

public abstract class DnhySpaceApplicationTestBase<TStartupModule> : DnhySpaceTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
