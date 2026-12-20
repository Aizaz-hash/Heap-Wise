using HeapWise.Collectors.Kubernetes;
using HeapWise.Core.Model;
using k8s;

var config = KubernetesClientConfiguration.BuildConfigFromConfigFile();
using var client = new Kubernetes(config);

var reader = new WorkloadReader(client);
var workload = await reader.ReadAsync(WorkloadKind.StatefulSet, "heapwise-lab", "memlab-stateful");

var podReader = new PodReader(client);
var podContainers = await podReader.ReadAsync(workload);

foreach (var podContainer in podContainers)
{
    Console.WriteLine($"Pod: {podContainer.PodName}");
    Console.WriteLine($"  Memory request: {podContainer.Spec.Resources.MemoryRequestBytes?.ToString() ?? "not set"}");
    Console.WriteLine($"  Restarts:       {podContainer.RestartCount}");
    Console.WriteLine($"  OOMKilled:      {podContainer.WasOomKilled}");
}