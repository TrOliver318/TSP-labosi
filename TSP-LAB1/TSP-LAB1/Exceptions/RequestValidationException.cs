namespace TSP_LAB1.Exceptions;

public sealed class RequestValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public RequestValidationException(
        IDictionary<string, string[]> errors)
        : base("Request validation failed.")
    {
        Errors = errors;
    }
}