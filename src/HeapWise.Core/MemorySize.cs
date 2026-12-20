namespace HeapWise.Core;

public static class MemorySize
{
    private const long BytesPerMegabyte = 1024 * 1024;

    public static double ToMegabytes(long bytes)
    {
        return (double)bytes / BytesPerMegabyte;
    }
}