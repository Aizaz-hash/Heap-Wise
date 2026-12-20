using HeapWise.Collectors.Kubernetes;
using HeapWise.Core.Model;
using k8s;

var config = KubernetesClientConfiguration.BuildConfigFromConfigFile();
using var client = new Kubernetes(config);

var reader = new WorkloadReader(client);
var workload = await reader.ReadAsync(WorkloadKind.StatefulSet, "heapwise-lab", "memlab-stateful");

Console.WriteLine(workload.Id);
Console.WriteLine($"Replicas: {workload.Replicas}");

foreach (var container in workload.Containers)
{
    Console.WriteLine($"Container: {container.Name} ({container.Image})");
    Console.WriteLine($"  Memory request: {container.Resources.MemoryRequestBytes?.ToString() ?? "not set"}");
    Console.WriteLine($"  Memory limit:   {container.Resources.MemoryLimitMegabytes} MB");
    Console.WriteLine($"  CPU limit:      {container.Resources.CpuLimitCores?.ToString() ?? "not set"}");
    Console.WriteLine($"  GC mode:        {container.Gc.Mode?.ToString() ?? "not set"}");
}