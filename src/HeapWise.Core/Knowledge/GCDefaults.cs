namespace HeapWise.Core.Knowledge;

public sealed record GCDefaults(int DotNetMajor, Sourced<int> HeapHardLimitPercent, Sourced<long> MinimumHeapHardLimitBytes, Sourced<bool> DatasEnabled)
{
    public long HeapHardLimitFor(long memoryLimitBytes) => Math.Max(MinimumHeapHardLimitBytes.Value, memoryLimitBytes * HeapHardLimitPercent.Value / 100);
}