using DnhySpace.Samples;
using Xunit;

namespace DnhySpace.EntityFrameworkCore.Domains;

[Collection(DnhySpaceTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<DnhySpaceEntityFrameworkCoreTestModule>
{

}
