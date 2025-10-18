using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Silhouette;

namespace SharpInsights.Mvp.Profiler.Helpers;

internal static class FunctionInfoHelper
{
    private static CorProfilerCallback11? _profiler;
    private static DataPublisherHelper? _publisher;

    public static unsafe HResult Initialize(CorProfilerCallback11 profiler)
    {
        var consumer = Environment.GetEnvironmentVariable("SHARP_INSIGHTS_CONSUMER") ?? "SHARP_INSIGHTS_CONSUMER";
        _publisher = new DataPublisherHelper(profiler, consumer);

        _profiler = profiler;
        return profiler.ICorProfilerInfo4.SetEnterLeaveFunctionHooks3WithInfo(
            (void*)EnterPtr,
            (void*)LeavePtr,
            (void*)TailcallPtr);
    }

    // Métodos de callback
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static unsafe void FunctionEnter3WithInfo(FunctionId funcId, COR_PRF_FRAME_INFO frameInfo, void* clientData)
    {
        if (_profiler is not null)
        {
            var nullableMethodRef = MethodReferenceFactory.Create(_profiler, funcId);
            if (nullableMethodRef.HasValue)
            {
                var methodRef = nullableMethodRef.Value;
                methodRef.State = 1;
                _publisher?.Publish(methodRef.ToString());
                return;
            }
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static unsafe void FunctionLeave3WithInfo(FunctionId funcId, COR_PRF_FRAME_INFO frameInfo, void* clientData)
    {
        if (_profiler is not null)
        {
            var nullableMethodRef = MethodReferenceFactory.Create(_profiler, funcId);
            if (nullableMethodRef.HasValue)
            {
                var methodRef = nullableMethodRef.Value;
                methodRef.State = 0;
                _publisher?.Publish(methodRef.ToString());
                return;
            }
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static unsafe void FunctionTailcall3WithInfo(FunctionId funcId, COR_PRF_FRAME_INFO frameInfo, void* clientData)
    {
        if (_profiler is not null)
        {
            var nullableMethodRef = MethodReferenceFactory.Create(_profiler, funcId);
            if (nullableMethodRef.HasValue)
            {
                var methodRef = nullableMethodRef.Value;
                methodRef.State = -1;
                _publisher?.Publish(methodRef.ToString());
                return;
            }
        }
    }

    private static unsafe delegate* unmanaged[Stdcall]<FunctionId, COR_PRF_FRAME_INFO, void*, void> EnterPtr = &FunctionEnter3WithInfo;
    private static unsafe delegate* unmanaged[Stdcall]<FunctionId, COR_PRF_FRAME_INFO, void*, void> LeavePtr = &FunctionLeave3WithInfo;
    private static unsafe delegate* unmanaged[Stdcall]<FunctionId, COR_PRF_FRAME_INFO, void*, void> TailcallPtr = &FunctionTailcall3WithInfo;
    
}
