using System.Runtime;
using Microsoft.AspNetCore.Mvc;

namespace NativeMemoryLab.Controllers;

[ApiController]
[Route("gc")]
public class GcController : ControllerBase
{
    [HttpGet]
    public object Get()
    {
        return new
        {
            Cpus = Environment.ProcessorCount,
            ServerGc = GCSettings.IsServerGC,
            HeapCount = GC.GetConfigurationVariables()["HeapCount"],
            HeapLimitMB = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / 1024 / 1024
        };
    }
}