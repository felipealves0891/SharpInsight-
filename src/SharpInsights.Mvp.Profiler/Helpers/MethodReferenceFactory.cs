using System;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpInsights.Mvp.Profiler.Models;
using Silhouette;

namespace SharpInsights.Mvp.Profiler.Helpers;

internal static class MethodReferenceFactory
{
    public static MethodReference? Create(CorProfilerCallback11 _profiler, FunctionId functionId)
    {
        try
        {
            var functionInfo = _profiler.ICorProfilerInfo.GetFunctionInfo(functionId).ThrowIfFailed();
            using var metaDataImport = _profiler.ICorProfilerInfo.GetModuleMetaData(functionInfo.ModuleId, CorOpenFlags.ofRead, KnownGuids.IMetaDataImport).ThrowIfFailed().Wrap();
            var methodProperties = metaDataImport.Value.GetMethodProps(new MdMethodDef(functionInfo.Token)).ThrowIfFailed();
            var typeDefProps = metaDataImport.Value.GetTypeDefProps(methodProperties.Class).ThrowIfFailed();

            var moduleInfo = _profiler.ICorProfilerInfo.GetModuleInfo(functionInfo.ModuleId).ThrowIfFailed();
            string modulePath = moduleInfo.ModuleName;
            string pdbPath = Path.ChangeExtension(modulePath, ".pdb");

            var scopeProps = metaDataImport.Value.GetScopeProps().ThrowIfFailed();
            string assemblyName = scopeProps.Name;

            var sourcePosition = GetReferenceSource(pdbPath, functionInfo.Token);
            return new MethodReference
            {
                Name = methodProperties.Name,
                Class = typeDefProps.TypeName,
                Assembly = assemblyName,
                File = sourcePosition.File,
                Line = sourcePosition.Line,
                Column = sourcePosition.Column,
                Timestamp = DateTimeOffset.Now.ToUnixTimeSeconds()
            };
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return null;
        }
    }
    
    private static (string File, int Line, int Column) GetReferenceSource(string pdbPath, int methodToken)
    {
        if (!File.Exists(pdbPath))
            return ("", 0, 0);

        try
        {
            using var provider = MetadataReaderProvider.FromMetadataStream(File.OpenRead(pdbPath));
            var reader = provider.GetMetadataReader();

            var methodHandle = (MethodDefinitionHandle)MetadataTokens.Handle(methodToken);
            var methodDebugInfo = reader.GetMethodDebugInformation(methodHandle);
            var sp = methodDebugInfo.GetSequencePoints()
                .Where(sp => sp.StartLine < 16707566) // ignora linhas ocultas
                .OrderBy(sp => sp.Offset)
                .FirstOrDefault();

            var documentHandle = methodDebugInfo.Document;
            var document = reader.GetDocument(documentHandle);
            var name = reader.GetString(document.Name);
            return (name, sp.StartLine, sp.StartColumn);
        }
        catch (Exception)
        {
            return ("", 0, 0);
        }
    }
}
