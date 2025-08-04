using System.Text;

namespace PostCodeProcessor.Extensions;

public static class ObjectExtensions
{
    public static string ToDefinition(this object obj)
    {
        var sb = new StringBuilder();

        foreach (var prop in obj.GetType().GetProperties())
        {
            if (sb.Length > 0)
                sb.Append(", ");
            sb.Append($"{prop.Name}: {prop.GetValue(obj)}");
        }

        return sb.ToString();
    }
}
