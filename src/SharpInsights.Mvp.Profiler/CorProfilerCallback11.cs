using Serilog;
using SharpInsights.Mvp.Profiler.Helpers;
using SharpInsights.Mvp.Profiler.Models;
using Silhouette;
using System.Collections.Concurrent;

namespace SharpInsights.Mvp.Profiler;

internal class CorProfilerCallback11 : CorProfilerCallback11Base
{
    private Timer? _timer;
    private readonly ILogger _loggger;
    private readonly OnTickHelper _helper;

    public CorProfilerCallback11()
    {
        var assembly = Environment.GetEnvironmentVariable("SHARP_INSIGHTS_ASSEMBLY");
        _helper = new OnTickHelper(this, assembly);

        _loggger = new LoggerConfiguration()
            .WriteTo.File(@"D:\Source\Logs\SharpInsights\profiler.log",
                Serilog.Events.LogEventLevel.Information,
                rollingInterval: RollingInterval.Hour)
            .CreateLogger();
    }

    public ConcurrentDictionary<ThreadId, int> Threads { get; init; } = new();
    public ConcurrentDictionary<Guid, ConcurrentQueue<MethodReference>> ExecuteStack { get; init; } = new();
    public ILogger Loggger => _loggger;

    protected unsafe override HResult Initialize(int iCorProfilerInfoVersion)
    {
        _loggger.Information("[+] Initialize version {0}...", iCorProfilerInfoVersion);
        if (iCorProfilerInfoVersion < 10)
        {
            _loggger.Warning("[-] Fail: iCorProfilerInfoVersion is less 10...");
            return HResult.E_FAIL;
        }

        var result = ICorProfilerInfo.SetEventMask(
            COR_PRF_MONITOR.COR_PRF_ENABLE_STACK_SNAPSHOT |
            COR_PRF_MONITOR.COR_PRF_MONITOR_THREADS |
            COR_PRF_MONITOR.COR_PRF_MONITOR_ENTERLEAVE |
            COR_PRF_MONITOR.COR_PRF_ENABLE_FUNCTION_ARGS |
            COR_PRF_MONITOR.COR_PRF_ENABLE_FUNCTION_RETVAL |
            COR_PRF_MONITOR.COR_PRF_ENABLE_FRAME_INFO);

        _loggger.Information("[+] ICorProfilerInfo SetEventMask {0}...", result);

        result = FunctionInfoHelper.Initialize(this);

        _loggger.Information("[+] FunctionInfoHelper Initialize {0}...", result);

        if (result)
        {
            //_timer = new Timer(_helper.OnTick, this, 0, 100);
            _loggger.Information("[+] Start timer...", result);
        }
        
        return result;
    }

    protected override HResult Shutdown()
    {
        var filename = @$"D:\Source\Logs\SharpInsights\output_{Guid.NewGuid()}.json";
        File.WriteAllText(filename, MethodReferenceJsonSerializer.Serialize(ExecuteStack));
        return base.Shutdown();
    }

    protected override HResult ThreadAssignedToOSThread(ThreadId managedThreadId, int osThreadId)
    {
        _loggger.Debug("[+] ThreadAssignedToOSThread({0}, {1})", managedThreadId, osThreadId);
        Threads[managedThreadId] = osThreadId;
        return HResult.S_OK;
    }

    protected override HResult ThreadDestroyed(ThreadId threadId)
    {
        _loggger.Debug("[+] ThreadDestroyed({0})", threadId);
        Threads.TryRemove(threadId, out _);
        return HResult.S_OK;
    }

}