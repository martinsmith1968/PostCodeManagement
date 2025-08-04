using CommandLine;

namespace PostCodeProcessor.Commands;

public class BaseCommandOptions
{
    [Option('d', "data", Required = false, HelpText = "Directory Path to root on ONS Data")]
    public string ONSDataPath { get; set; }
}
