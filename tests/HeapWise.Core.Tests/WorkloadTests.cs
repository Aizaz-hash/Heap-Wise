using HeapWise.Core.Model;

namespace HeapWise.Core.Tests.Model;

public class WorkloadTests
{
    private static ContainerSpec CreateContainer(Dictionary<string, string> environment)
    {
        var resources = new ContainerResources(null, 536870912, null, 1);

        return new ContainerSpec("api", "shop/api:1.0", resources, environment);
    }

    [Fact]
    public void ContainerSpec_Gc_ReadsItsEnvironment()
    {
        var container = CreateContainer(new() { ["DOTNET_gcServer"] = "1" });

        Assert.Equal(GcMode.Server, container.Gc.Mode);
    }

    [Fact]
    public void ContainerSpec_WithSeparateEqualDictionaries_IsNotEqual()
    {
        var first = CreateContainer(new() { ["A"] = "1" });
        var second = CreateContainer(new() { ["A"] = "1" });

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Workload_Id_CombinesNamespaceKindAndName()
    {
        var workload = new Workload(WorkloadKind.Deployment, "shop", "api", 3, [CreateContainer(new())]);

        Assert.Equal("shop/Deployment/api", workload.Id);
    }
}