using System;
using System.Threading.Tasks;
using Soenneker.Blazor.CallbackRegistry.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Blazor.CallbackRegistry.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class BlazorCallbackRegistryTests : HostedUnitTest
{
    private readonly IBlazorCallbackRegistry _util;

    public BlazorCallbackRegistryTests(Host host) : base(host)
    {
        _util = Resolve<IBlazorCallbackRegistry>(true);
    }

    [Test]
    public async Task Missing_metadata_is_rejected_before_JS_initialization()
    {
        await ExpectMissingMetadata(() => _util.Register<int>("id", static _ => Task.CompletedTask, null!));
        await ExpectMissingMetadata(() => _util.Register<int, int>("id", 1, static (_, _) => Task.CompletedTask, null!));
    }

    private static async Task ExpectMissingMetadata(Func<ValueTask> register)
    {
        try
        {
            await register();
        }
        catch (ArgumentNullException ex) when (ex.ParamName == "typeInfo")
        {
            return;
        }

        throw new InvalidOperationException("Expected missing JSON metadata to be rejected.");
    }
}
