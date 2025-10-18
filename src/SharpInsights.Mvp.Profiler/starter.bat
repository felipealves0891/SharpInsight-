set CORECLR_ENABLE_PROFILING=0
dotnet publish /p:NativeLib=Shared /p:SelfContained=true -r win-x64 -c Release
dotnet build D:\Source\Repos\Dotnet\SharpInsights\src\SharpInsights.Mvp

set CORECLR_ENABLE_PROFILING=1
set CORECLR_PROFILER={1A0E4016-6891-4685-A6EA-D21DE5CBEE5C}
set CORECLR_PROFILER_PATH=D:\Source\Repos\Dotnet\SharpInsights\src\SharpInsights.Mvp.Profiler\bin\Release\net9.0\win-x64\publish\SharpInsights.Mvp.Profiler.dll
set SHARP_INSIGHTS_ASSEMBLY=SharpInsights.Mvp
set SHARP_INSIGHTS_CONSUMER=SharpInsights.Mvp
dotnet D:\Source\Repos\Dotnet\SharpInsights\src\SharpInsights.Mvp\bin\Debug\net9.0\SharpInsights.Mvp.dll