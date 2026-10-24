using DnhySpace.Samples;
using Xunit;

namespace DnhySpace.EntityFrameworkCore.Applications;

[Collection(DnhySpaceTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<DnhySpaceEntityFrameworkCoreTestModule>
{

}
