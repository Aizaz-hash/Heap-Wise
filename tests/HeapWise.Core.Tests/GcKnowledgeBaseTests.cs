using HeapWise.Core.Knowledge;

namespace HeapWise.Core.Tests;

public class GCKnowledgeBaseTests
{
    [Theory]
    [InlineData(8, false)]
    [InlineData(9, true)]
    [InlineData(10, true)]
    public void ForVersion_KnowsDatasDefault(int version, bool expected)
    {
        var defaults = GCKnowledgeBase.ForVersion(version);

        Assert.NotNull(defaults);
        Assert.Equal(expected, defaults.DatasEnabled.Value);
    }

    [Theory]
    [InlineData(536870912L, 402653184L)]
    [InlineData(16777216L, 20971520L)]
    public void HeapHardLimitFor_UsesPercentOrMinimum(long memoryLimit, long expected)
    {
        var defaults = GCKnowledgeBase.ForVersion(10);

        Assert.NotNull(defaults);
        Assert.Equal(expected, defaults.HeapHardLimitFor(memoryLimit));
    }

    [Fact]
    public void ForVersion_UnknownVersion_ReturnsNull()
    {
        Assert.Null(GCKnowledgeBase.ForVersion(7));
    }
}