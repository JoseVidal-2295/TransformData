namespace TransformData.Core;

public sealed class InvalidPatternException : Exception
{
    public InvalidPatternException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
