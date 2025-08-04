using StructureMap;

namespace PostCodeProcessor.Commands.Interfaces;

public interface ICommandOptions
{
    void Execute(IContainer container);
}
