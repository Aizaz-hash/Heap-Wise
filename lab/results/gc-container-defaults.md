# Experiment 3: how container limits change the GC

Setup: ASP.NET Core app on .NET 10, Docker Desktop, no GC settings configured. Values come from the lab app's `/gc` endpoint.

| Run | Memory limit | CPU limit | CPUs seen | Server GC | Heap count | Heap limit (MiB) |
| --- | --- | --- | --- | --- | --- | --- |
| A | 512 MiB | 0.5 | 1 | No | 1 | 384 |
| B | 512 MiB | 1.5 | 2 | Yes | 2 | 384 |
| C | 512 MiB | 4 | 4 | Yes | 4 | 384 |
| D | 100 MiB | 4 | 4 | Yes | 4 | 75 |

## Conclusions

1. **The CPU limit is rounded up** to a whole number of CPUs.
2. **One CPU means Workstation GC**, even though ASP.NET Core uses Server GC by default.
3. **The reported heap count matches the CPUs seen.** DATAS is on by default in .NET 10 and can use fewer heaps while running, so this is not proof of how many are active.
4. **The default heap limit is 75% of the memory limit** in all four runs.
5. **Low memory did not force Workstation GC**: at 100 MiB, Server GC was still used.

## Limits of this experiment

- Only .NET 10 was measured. .NET 8 and 9 rely on the documentation.
- The 20 MB minimum heap limit was not tested.

## Testing note

Docker allows extra swap when only `--memory` is set. In one run, a container with a 512 MiB limit survived a 500 MB native allocation by using about 53 MiB of swap. Use `--memory-swap` with the same value as `--memory` when testing OOMKills.
