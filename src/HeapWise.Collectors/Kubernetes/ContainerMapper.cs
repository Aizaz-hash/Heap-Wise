using HeapWise.Core.Model;
using k8s.Models;

namespace HeapWise.Collectors.Kubernetes;

public static class ContainerMapper
{
    private static readonly string[] AllowedPrefixes = ["DOTNET_", "MALLOC_"];

    public static ContainerSpec ToContainerSpec(V1Container container)
    {
        return new ContainerSpec(
            container.Name,
            container.Image,
            ToResources(container.Resources),
            ToEnvironment(container.Env));
    }

    private static ContainerResources ToResources(V1ResourceRequirements? resources)
    {
        return new ContainerResources(
            (long?)Read(resources?.Requests, "memory"),
            (long?)Read(resources?.Limits, "memory"),
            (double?)Read(resources?.Requests, "cpu"),
            (double?)Read(resources?.Limits, "cpu"));
    }

    private static decimal? Read(IDictionary<string, ResourceQuantity>? quantities, string name)
    {
        if (quantities is not null && quantities.TryGetValue(name, out var quantity))
        {
            return quantity.ToDecimal();
        }

        return null;
    }

    private static Dictionary<string, string> ToEnvironment(IList<V1EnvVar>? variables)
    {
        var environment = new Dictionary<string, string>();

        foreach (var variable in variables ?? [])
        {
            if (variable.Value is not null && AllowedPrefixes.Any(p => variable.Name.StartsWith(p, StringComparison.Ordinal)))
            {
                environment[variable.Name] = variable.Value;
            }
        }

        return environment;
    }
}