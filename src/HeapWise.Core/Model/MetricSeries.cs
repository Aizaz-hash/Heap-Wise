namespace HeapWise.Core.Model;

public sealed record MetricSeries(string Name, IReadOnlyList<MetricSample> Samples)
{
    public double? Max()
    {
        if (Samples.Count == 0)
        {
            return null;
        }

        return Samples.Max(s => s.Value);
    }

    public double? Percentile(double percent)
    {
        if (percent is <= 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(percent), "Must be above 0 and at most 100.");
        }

        if (Samples.Count == 0)
        {
            return null;
        }

        var sorted = Samples.Select(s => s.Value).Order().ToArray();
        var rank = (int)Math.Ceiling(percent * sorted.Length / 100);

        return sorted[rank - 1];
    }
}