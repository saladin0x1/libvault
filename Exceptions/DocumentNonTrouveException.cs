namespace libvault.Exceptions;

public class DocumentNonTrouveException : Exception
{
    public DocumentNonTrouveException() : base("Le document n'a pas ete trouve.")
    {
    }

    public DocumentNonTrouveException(string message) : base(message)
    {
    }

    public DocumentNonTrouveException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public DocumentNonTrouveException(Guid id)
        : base($"Le document avec l'ID {id} n'a pas ete trouve.")
    {
    }
}
