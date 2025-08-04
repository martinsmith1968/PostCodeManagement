using System.IO;
using DNX.Extensions.Strings;

namespace ONSPostcodeData.Configuration;

public class ONSConfiguration : IONSConfiguration
{
    public string BasePath { get; set; }

    public string Identifier => (BasePath ?? string.Empty)
        .RemoveEndsWith(Path.DirectorySeparatorChar.ToString())
        .AfterLast(Path.DirectorySeparatorChar.ToString());
}
