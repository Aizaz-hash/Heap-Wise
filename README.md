# HeapWise

Find out why your .NET pod was OOMKilled.

HeapWise is a free, open-source command-line tool for .NET teams running on Kubernetes.

> **Status:** early development. There is nothing to install yet.

## The problem

Kubernetes kills a container when its total memory goes over the limit. For a .NET app, that total has three parts:

- **Managed heap:** your C# objects, cleaned up by the garbage collector (GC).
- **Native memory:** the runtime, libraries, thread stacks and allocator caches.
- **Kernel memory:** what Linux uses on the container's behalf, such as kernel stacks and page tables.

Most teams look at the heap first, but the heap can be small when the pod is killed. They are left to guess: raise the limit, or try random GC settings.

## What we measured

These results come from a small .NET 10 test app in this repository, running with a 512 MiB limit:

| Experiment | What the app reported | What happened |
| --- | --- | --- |
| [Native allocations](lab/results/native-allocation.md) | 2 MB heap | Killed after allocating too much native memory |
| [5,000 idle threads](lab/results/threads.md) | 169 MiB in use | The container was charged 338 MiB, twice as much |
| [GC under container limits](lab/results/gc-container-defaults.md) | Server GC or Workstation GC | The CPU limit decided which one, not the memory limit |

## What HeapWise will do

The first release is planned as one command, `kubectl heapwise explain`, that will:

- show which part of memory grew: heap, native or kernel
- explain the likely cause of an OOMKill, with the evidence behind it
- point out risky GC settings and suggest what to change

It will only read from your cluster, never change it. It will need no account and send no data to an outside service.

## Roadmap

- [x] Reproduce .NET memory problems in a lab
- [x] Read workloads, pods, restarts and OOMKills from Kubernetes
- [ ] Read memory history from Prometheus
- [ ] Break memory down into heap, native and kernel
- [ ] Add the first rules that explain OOMKills
- [ ] Release `kubectl heapwise explain`

Exact limit recommendations may follow, depending on what users need.

## Feedback

Has a .NET pod of yours been OOMKilled while its heap looked fine? Please [open an issue](https://github.com/Aizaz-hash/Heap-Wise/issues) and describe what happened. Real cases help decide which rules to build first.

## License

[Apache 2.0](LICENSE)
