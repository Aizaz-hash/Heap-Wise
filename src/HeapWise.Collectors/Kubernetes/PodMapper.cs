using HeapWise.Core.Model;
using k8s.Models;

namespace HeapWise.Collectors.Kubernetes;

public static class PodMapper
{
    public static List<PodContainer> ToPodContainers(V1Pod pod)
    {
        var result = new List<PodContainer>();

        foreach (var container in pod.Spec.Containers)
        {
            var status = pod.Status?.ContainerStatuses?.FirstOrDefault(s => s.Name == container.Name);

            result.Add(new PodContainer(
                pod.Metadata.Name,
                ContainerMapper.ToContainerSpec(container),
                status?.RestartCount ?? 0,
                IsOomKilled(status?.State) || IsOomKilled(status?.LastState)));
        }

        return result;
    }

    private static bool IsOomKilled(V1ContainerState? state)
    {
        return state?.Terminated?.Reason == "OOMKilled";
    }
}