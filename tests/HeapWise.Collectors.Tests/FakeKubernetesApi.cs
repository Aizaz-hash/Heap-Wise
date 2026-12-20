using System.Net;
using System.Text;
using k8s;

namespace HeapWise.Collectors.Tests;

public sealed class FakeKubernetesApi : DelegatingHandler
{
    private readonly Dictionary<string, string> _responses = new();

    public List<string> RequestedUrls { get; } = [];

    public void Respond(string path, string json)
    {
        _responses[path] = json;
    }

    public IKubernetes CreateClient()
    {
        var config = new KubernetesClientConfiguration { Host = "http://fake-cluster" };

        return new k8s.Kubernetes(config, this);
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var url = request.RequestUri!;
        RequestedUrls.Add(Uri.UnescapeDataString(url.PathAndQuery));

        var response = new HttpResponseMessage(HttpStatusCode.NotFound) { RequestMessage = request };
        var json = "{}";

        if (_responses.TryGetValue(url.AbsolutePath, out var found))
        {
            response.StatusCode = HttpStatusCode.OK;
            json = found;
        }

        response.Content = new StringContent(json, Encoding.UTF8, "application/json");

        return Task.FromResult(response);
    }
}