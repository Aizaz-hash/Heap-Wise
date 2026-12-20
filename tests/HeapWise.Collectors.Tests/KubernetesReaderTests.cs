using HeapWise.Collectors.Kubernetes;
using HeapWise.Core.Model;
using k8s.Autorest;

namespace HeapWise.Collectors.Tests;

public class KubernetesReaderTests
{
    private const string DeploymentPath = "/apis/apps/v1/namespaces/shop/deployments/api";
    private const string PodsPath = "/api/v1/namespaces/shop/pods";

    private const string DeploymentJson = """
        {
          "metadata": { "name": "api", "namespace": "shop" },
          "spec": {
            "replicas": 3,
            "selector": { "matchLabels": { "app": "api" } },
            "template": {
              "spec": {
                "containers": [
                  {
                    "name": "api",
                    "image": "shop/api:1.0",
                    "env": [ { "name": "DOTNET_gcServer", "value": "1" } ],
                    "resources": { "limits": { "memory": "512Mi", "cpu": "1500m" } }
                  }
                ]
              }
            }
          }
        }
        """;

    private const string PodsJson = """
        {
          "items": [
            {
              "metadata": { "name": "api-x1" },
              "spec": { "containers": [ { "name": "api", "image": "shop/api:1.0" } ] },
              "status": {
                "containerStatuses": [
                  {
                    "name": "api",
                    "restartCount": 2,
                    "lastState": { "terminated": { "reason": "OOMKilled", "exitCode": 137 } }
                  }
                ]
              }
            },
            {
              "metadata": { "name": "api-x2" },
              "spec": { "containers": [ { "name": "api", "image": "shop/api:1.0" } ] }
            }
          ]
        }
        """;

    [Fact]
    public async Task WorkloadReader_ReadsDeployment()
    {
        var api = new FakeKubernetesApi();
        api.Respond(DeploymentPath, DeploymentJson);
        var reader = new WorkloadReader(api.CreateClient());

        var workload = await reader.ReadAsync(WorkloadKind.Deployment, "shop", "api");

        Assert.Equal("shop/Deployment/api", workload.Id);
        Assert.Equal(3, workload.Replicas);

        var container = Assert.Single(workload.Containers);
        Assert.Equal(512, container.Resources.MemoryLimitMegabytes);
        Assert.Equal(1.5, container.Resources.CpuLimitCores);
        Assert.Equal(GcMode.Server, container.Gc.Mode);
    }

    [Fact]
    public async Task WorkloadReader_MissingWorkload_Throws()
    {
        var reader = new WorkloadReader(new FakeKubernetesApi().CreateClient());

        await Assert.ThrowsAsync<HttpOperationException>(
            () => reader.ReadAsync(WorkloadKind.StatefulSet, "shop", "missing"));
    }

    [Fact]
    public async Task PodReader_ReportsRestartsAndOomKills()
    {
        var api = new FakeKubernetesApi();
        api.Respond(DeploymentPath, DeploymentJson);
        api.Respond(PodsPath, PodsJson);
        var reader = new PodReader(api.CreateClient());
        var workload = new Workload(WorkloadKind.Deployment, "shop", "api", 3, []);

        var pods = await reader.ReadAsync(workload);

        Assert.Equal(2, pods.Count);
        Assert.True(pods[0].WasOomKilled);
        Assert.Equal(2, pods[0].RestartCount);
        Assert.False(pods[1].WasOomKilled);
        Assert.Equal(0, pods[1].RestartCount);
        Assert.Contains(api.RequestedUrls, url => url.Contains("labelSelector=app=api"));
    }
}