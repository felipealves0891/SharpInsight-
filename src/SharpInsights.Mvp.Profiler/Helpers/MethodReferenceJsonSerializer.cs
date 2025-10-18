using System;
using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using SharpInsights.Mvp.Profiler.Models;

namespace SharpInsights.Mvp.Profiler.Helpers;

public class MethodReferenceJsonSerializer
{
    public static string Serialize(ConcurrentDictionary<Guid, ConcurrentQueue<MethodReference>> execution)
    {
        var firstArray = true;
        var sb = new StringBuilder();
        sb.Append("[");

        foreach (var queue in execution)
        {
            if (!firstArray) sb.Append(",");
            firstArray = false;

            sb.Append("[");
            var firstObject = true;

            while (queue.Value.TryDequeue(out var reference))
            {
                if (!firstObject) sb.Append(",");
                firstObject = false;
                sb.Append(reference.ToString());
            }

            sb.Append("]");
        }

        sb.Append("]");
        return sb.ToString();
        
    }   
}
