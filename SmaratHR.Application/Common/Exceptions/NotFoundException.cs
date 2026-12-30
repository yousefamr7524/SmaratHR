namespace SmaratHR.Application.Common.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException()
        : base("Resource was not found.")
    {
    }

    public NotFoundException(string message)
        : base(message)
    {
    }
}