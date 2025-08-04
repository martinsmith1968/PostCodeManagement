using DNX.Extensions.Strings;
using ONSPostcodeData.Configuration;
using PostCodeProcessor.Commands;

namespace PostCodeProcessor.Extensions;

public static class ONSConfigurationExtensions
{
    public static void Update(this ONSConfiguration configuration, BaseCommandOptions baseCommand)
    {
        if (!baseCommand?.ONSDataPath.IsNullOrWhiteSpace() ?? false)
        {
            configuration.BasePath = baseCommand.ONSDataPath
                .ReplaceEnvironmentVariables()
                .FixPathSeparators();
        }
    }
}
