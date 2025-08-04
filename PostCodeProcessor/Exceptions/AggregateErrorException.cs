namespace PostCodeProcessor.Exceptions;

public class AggregateErrorException : Exception
{
    public AggregateErrorException(IEnumerable<string> messages)
        : base(string.Join(Environment.NewLine, messages))
    {
    }

    public AggregateErrorException(IEnumerable<string> messages, Exception innerException)
        : base(string.Join(Environment.NewLine, messages), innerException)
    {
    }
}
