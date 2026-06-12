namespace Shimakaze.Foundation.Runtime.Threading;

public enum DispatcherTaskStatus
{
    WaitingToRun,
    Running,
    Completed,
    Canceled,
    Faulted,
}