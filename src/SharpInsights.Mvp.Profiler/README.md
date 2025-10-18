dotnet publish /p:NativeLib=Shared /p:SelfContained=true -r win-x64 -c Release

##################################################################################

set CORECLR_ENABLE_PROFILING=1
set CORECLR_PROFILER={B3A10128-F10D-4044-AB27-A799DB8B7E4F}
set CORECLR_PROFILER_PATH=D:\Source\Repos\Dotnet\SharpInsights\src\SharpInsights.Mvp.Profiler\bin\Release\net9.0\win-x64\native\SharpInsights.Mvp.Profiler.dll
dotnet D:\Source\Repos\Dotnet\StupidConsole\bin\Debug\net9.0\StupidConsole.dll



