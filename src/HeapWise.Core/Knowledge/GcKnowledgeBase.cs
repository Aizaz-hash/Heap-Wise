namespace HeapWise.Core.Knowledge;

public static class GCKnowledgeBase
{
    private const string GcConfig = "https://learn.microsoft.com/en-us/dotnet/core/runtime-config/garbage-collector";
    private const string Datas = "https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/datas";

    private static readonly Dictionary<int, GCDefaults> ByVersion = new()
    {
        [8] = Create(8, datasEnabled: false),
        [9] = Create(9, datasEnabled: true),
        [10] = Create(10, datasEnabled: true),
    };

    public static GCDefaults? ForVersion(int dotNetMajor)
    {
        return ByVersion.GetValueOrDefault(dotNetMajor);
    }

    private static GCDefaults Create(int dotNetMajor, bool datasEnabled)
    {
        return new GCDefaults(
            dotNetMajor,
            new Sourced<int>(75, GcConfig + "#heap-hard-limit-percent"),
            new Sourced<long>(20L * 1024 * 1024, GcConfig + "#heap-hard-limit"),
            new Sourced<bool>(datasEnabled, Datas));
    }
}