using HeapWise.Collectors.Kubernetes;
using k8s.Models;

namespace HeapWise.Collectors.Tests;

public class ContainerMapperTests
{
    [Fact]
    public void ToContainerSpec_ConvertsQuantities()
    {
        var container = new V1Container
        {
            Name = "api",
            Image = "memlab:1",
            Resources = new V1ResourceRequirements
            {
                Requests = new Dictionary<string, ResourceQuantity> { ["memory"] = new("256Mi"), ["cpu"] = new("500m") },
                Limits = new Dictionary<string, ResourceQuantity> { ["memory"] = new("512Mi"), ["cpu"] = new("1") }
            }
        };

        var resources = ContainerMapper.ToContainerSpec(container).Resources;

        Assert.Equal(268435456, resources.MemoryRequestBytes);
        Assert.Equal(536870912, resources.MemoryLimitBytes);
        Assert.Equal(0.5, resources.CpuRequestCores);
        Assert.Equal(1, resources.CpuLimitCores);
    }

    [Fact]
    public void ToContainerSpec_NothingSet_ReturnsNullsAndNoEnvironment()
    {
        var spec = ContainerMapper.ToContainerSpec(new V1Container { Name = "api", Image = "memlab:1" });

        Assert.Null(spec.Resources.MemoryLimitBytes);
        Assert.Null(spec.Resources.CpuLimitCores);
        Assert.Empty(spec.Environment);
    }

    [Fact]
    public void ToContainerSpec_KeepsOnlyAllowedVariables()
    {
        var container = new V1Container
        {
            Name = "api",
            Image = "memlab:1",
            Env =
            [
                new V1EnvVar { Name = "DOTNET_gcServer", Value = "1" },
                new V1EnvVar { Name = "MALLOC_ARENA_MAX", Value = "2" },
                new V1EnvVar { Name = "DB_PASSWORD", Value = "secret" }
            ]
        };

        var environment = ContainerMapper.ToContainerSpec(container).Environment;

        Assert.Equal(2, environment.Count);
        Assert.False(environment.ContainsKey("DB_PASSWORD"));
    }
}