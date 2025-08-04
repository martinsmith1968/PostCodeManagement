using DNX.Extensions.Strings;

namespace PostCodeProcessor.Extensions;

public static class StringExtensions
{
    public static string ReplaceEnvironmentVariables(this string text)
    {
        foreach (var key in Environment.GetEnvironmentVariables().Keys)
        {
            var index = key?.ToString();
            if (index.IsNullOrWhiteSpace())
                continue;

            text = text.Replace($"%{key}%", Environment.GetEnvironmentVariable(index), StringComparison.OrdinalIgnoreCase);
        }

        return text;
    }

    public static string FixPathSeparators(this string text)
    {
        return text
                .Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar)
                .Replace(new string(Path.DirectorySeparatorChar, 2), Path.DirectorySeparatorChar.ToString())
            ;
    }
}
