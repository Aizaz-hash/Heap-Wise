namespace HeapWise.Core.Model;

public sealed record Workload(WorkloadKind Kind, string Namespace, string Name, int Replicas, IReadOnlyList<ContainerSpec> Containers)
{
    public string Id
    {
        get
        {
            return $"{Namespace}/{Kind}/{Name}";
        }
    }
}