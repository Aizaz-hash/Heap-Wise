using HeapWise.Core.Model;
using k8s;
using k8s.Models;

namespace HeapWise.Collectors.Kubernetes;

public sealed class PodReader
{
    private readonly IKubernetes _client;

    public PodReader(IKubernetes client)
    {
        _client = client;
    }

    public async Task<IReadOnlyList<PodContainer>> ReadAsync(
        Workload workload,
        CancellationToken cancellationToken = default)
    {
        var selector = await ReadSelectorAsync(workload, cancellationToken);

        var pods = await _client.CoreV1.ListNamespacedPodAsync(
            workload.Namespace, labelSelector: ToText(selector), cancellationToken: cancellationToken);

        var result = new List<PodContainer>();

        foreach (var pod in pods.Items)
        {
            result.AddRange(PodMapper.ToPodContainers(pod));
        }

        return result;
    }

    private async Task<V1LabelSelector> ReadSelectorAsync(Workload workload, CancellationToken cancellationToken)
    {
        if (workload.Kind == WorkloadKind.Deployment)
        {
            var deployment = await _client.AppsV1.ReadNamespacedDeploymentAsync(
                workload.Name, workload.Namespace, cancellationToken: cancellationToken);

            return deployment.Spec.Selector;
        }

        var statefulSet = await _client.AppsV1.ReadNamespacedStatefulSetAsync(
            workload.Name, workload.Namespace, cancellationToken: cancellationToken);

        return statefulSet.Spec.Selector;
    }

    private static string ToText(V1LabelSelector selector)
    {
        if (selector.MatchExpressions?.Count > 0 || selector.MatchLabels is null || selector.MatchLabels.Count == 0)
        {
            throw new NotSupportedException("Only matchLabels selectors are supported.");
        }

        return string.Join(",", selector.MatchLabels.Select(label => $"{label.Key}={label.Value}"));
    }
}