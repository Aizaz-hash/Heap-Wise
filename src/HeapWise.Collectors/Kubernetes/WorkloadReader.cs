using HeapWise.Core.Model;
using k8s;

namespace HeapWise.Collectors.Kubernetes;

public sealed class WorkloadReader
{
    private readonly IKubernetes _client;

    public WorkloadReader(IKubernetes client)
    {
        _client = client;
    }

    public async Task<Workload> ReadAsync(WorkloadKind kind, string namespaceName, string name, CancellationToken cancellationToken = default)
    {
        if (kind == WorkloadKind.Deployment)
        {
            var deployment = await _client.AppsV1.ReadNamespacedDeploymentAsync(
                name, namespaceName, cancellationToken: cancellationToken);

            return WorkloadMapper.FromDeployment(deployment);
        }

        if (kind == WorkloadKind.StatefulSet)
        {
            var statefulSet = await _client.AppsV1.ReadNamespacedStatefulSetAsync(
                name, namespaceName, cancellationToken: cancellationToken);

            return WorkloadMapper.FromStatefulSet(statefulSet);
        }

        throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unsupported workload kind.");
    }
}