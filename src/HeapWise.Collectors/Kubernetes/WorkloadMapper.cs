using HeapWise.Core.Model;
using k8s.Models;

namespace HeapWise.Collectors.Kubernetes;

public static class WorkloadMapper
{
    public static Workload FromDeployment(V1Deployment deployment)
    {
        return Create(
            WorkloadKind.Deployment,
            deployment.Metadata,
            deployment.Spec.Replicas,
            deployment.Spec.Template);
    }

    public static Workload FromStatefulSet(V1StatefulSet statefulSet)
    {
        return Create(
            WorkloadKind.StatefulSet,
            statefulSet.Metadata,
            statefulSet.Spec.Replicas,
            statefulSet.Spec.Template);
    }

    private static Workload Create(WorkloadKind kind, V1ObjectMeta metadata, int? replicas, V1PodTemplateSpec template)
    {
        var containers = new List<ContainerSpec>();

        foreach (var container in template.Spec.Containers)
        {
            containers.Add(ContainerMapper.ToContainerSpec(container));
        }

        return new Workload(kind, metadata.NamespaceProperty, metadata.Name, replicas ?? 1, containers);
    }
}