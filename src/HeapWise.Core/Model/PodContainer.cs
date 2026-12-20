namespace HeapWise.Core.Model;

public sealed record PodContainer(string PodName, ContainerSpec Spec, int RestartCount, bool WasOomKilled);