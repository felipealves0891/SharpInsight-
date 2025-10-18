using System;

namespace SharpInsights.Analysis.Helpers;

public static class TextNormalizeHelper
{
    public static string DiagramNormalize(this string text)
    {
        return text.Replace("<", "~")
                   .Replace(">", "~");
    }
}
