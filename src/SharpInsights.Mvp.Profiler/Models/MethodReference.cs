using System;

namespace SharpInsights.Mvp.Profiler.Models;

public struct MethodReference
{
    public int State { get; set; }
    public nuint Ip { get; set; }
    public string Name { get; set; }
    public string Class { get; set; }
    public string Assembly { get; set; }
    public string File { get; set; }
    public int Line { get; set; }
    public int Column { get; set; }
    public long Timestamp { get; set; }

    public override string ToString()
    {
        return $"{{ \"state\": {State}, \"ip\": {Ip}, \"name\": \"{Name}\", \"class\": \"{Class}\", \"assembly\": \"{Assembly}\", \"file\": \"{File.Replace("\\", "/")}\", \"line\": {Line}, \"column\": {Column}, \"timestamp\": {Timestamp} }}";
    }
}
