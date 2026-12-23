using Soenneker.Darvas.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Darvas.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class DarvasOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IDarvasOpenApiClientUtil _openapiclientutil;

    public DarvasOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IDarvasOpenApiClientUtil>(true);
    }

    [Test]
    public async System.Threading.Tasks.Task ReusesConfiguredClient()
    {
        var first = await _openapiclientutil.Get();
        var second = await _openapiclientutil.Get();
        await Assert.That(ReferenceEquals(first, second)).IsTrue();
        var request = first.Filings.ToGetRequestInformation();
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://api.darvas.app/v1/filings");
    }
}


