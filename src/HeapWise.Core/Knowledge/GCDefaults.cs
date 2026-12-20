namespace HeapWise.Core.Knowledge;

public sealed record GCDefaults(int DotNetMajor, Sourced<int> HeapHardLimitPercent, Sourced<long> MinimumHeapHardLimitBytes, Sourced<bool> DatasEnabled)
{
    public long HeapHardLimitFor(long memoryLimitBytes)
    {
        var percentOfLimit = memoryLimitBytes * HeapHardLimitPercent.Value / 100;

        return Math.Max(MinimumHeapHardLimitBytes.Value, percentOfLimit);
    }
}