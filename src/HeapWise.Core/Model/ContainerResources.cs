namespace HeapWise.Core.Model;

public sealed record ContainerResources(long? MemoryRequestBytes, long? MemoryLimitBytes, double? CpuRequestCores,double? CpuLimitCores)
{
    public double? MemoryLimitMegabytes
    {
        get
        {
            if (MemoryLimitBytes is null)
            {
                return null;
            }

            return MemorySize.ToMegabytes(MemoryLimitBytes.Value);
        }
    }
}