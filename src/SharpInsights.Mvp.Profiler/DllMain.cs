using Silhouette;
using System.Runtime.InteropServices;

namespace SharpInsights.Mvp.Profiler;

internal class DllMain
{
    private static ClassFactory? _instance;

    [UnmanagedCallersOnly(EntryPoint = "DllGetClassObject")]
    public static unsafe HResult DllGetClassObject(Guid* rclsid, Guid* riid, nint* ppv)
    {
        if (*rclsid != new Guid("1A0E4016-6891-4685-A6EA-D21DE5CBEE5C"))
        {
            return HResult.E_NOINTERFACE;
        }

        _instance = new Silhouette.ClassFactory(new CorProfilerCallback11());
        *ppv = _instance.IClassFactory;

        return HResult.S_OK;
    }
}