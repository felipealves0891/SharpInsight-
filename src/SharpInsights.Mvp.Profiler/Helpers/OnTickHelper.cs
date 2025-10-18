using System;
using System.Collections.Concurrent;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpInsights.Mvp.Profiler.Models;
using Silhouette;

namespace SharpInsights.Mvp.Profiler.Helpers;

internal class OnTickHelper
{
    private readonly CorProfilerCallback11 _profiler;
    private readonly string? _assembly;

    public OnTickHelper(CorProfilerCallback11 profiler, string? assembly)
    {
        _profiler = profiler;
        _assembly = assembly;
    } 

    public unsafe void OnTick(object? _)
    {
        var currentQueue = new ConcurrentQueue<MethodReference>();

        var result = _profiler.ICorProfilerInfo10.SuspendRuntime();
        if (!result)
            return;

        StackWalkContext context = default;
        foreach (var (threadId, osThreadId) in _profiler.Threads)
        {
            context.Count = 0;
            result = _profiler.ICorProfilerInfo2.DoStackSnapshot(threadId, &WalkThread, COR_PRF_SNAPSHOT_INFO.COR_PRF_SNAPSHOT_DEFAULT, &context, null, 0);

            if (!result)
                continue;

            for (int i = 0; i < context.Count; i++)
            {
                var ip = context.Frames[i];
                var methodReference = ResolveMethodName(ip, threadId);
                if (methodReference is null)
                    continue;

                var assembly = methodReference.Value.Assembly;
                if (_assembly is not null && !assembly.Contains(_assembly))
                    continue;

                if (methodReference.Value.Line == 0)
                    continue;

                currentQueue.Enqueue(methodReference.Value);
            }
        }

        _ = _profiler.ICorProfilerInfo10.ResumeRuntime();
        _profiler.ExecuteStack[Guid.NewGuid()] = currentQueue;
    }

    private MethodReference? ResolveMethodName(nint ip, ThreadId threadId)
    {
        try
        {
            var functionId = _profiler.ICorProfilerInfo.GetFunctionFromIP(ip).ThrowIfFailed();
            var nullableReference = MethodReferenceFactory.Create(_profiler, functionId);
            if (nullableReference is null)
                return nullableReference;

            var reference = nullableReference.Value;
            reference.Ip = threadId.Value;
            return reference;    
        }
        catch (System.Exception)
        {
            return null;
        }
        
    }

    private struct StackWalkContext
    {
        public const int MaxFrames = 1024;
        public FramesArray Frames;
        public int Count;

        [InlineArray(MaxFrames)]
        public struct FramesArray
        {
            private nint _frames;
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static unsafe HResult WalkThread(FunctionId funcId, nint ip, COR_PRF_FRAME_INFO frameInfo, uint contextSize, byte* context, void* clientData)
    {
        ref StackWalkContext stackWalkContext = ref *(StackWalkContext*)clientData;

        if (stackWalkContext.Count >= StackWalkContext.MaxFrames)
        {
            return HResult.E_ABORT;
        }

        stackWalkContext.Frames[stackWalkContext.Count++] = ip;

        return HResult.S_OK;
    }

}
