class ConflictException : Exception
{
    public ConflictException() : base("Conflict occured while processing the request")
    {
    }

    public ConflictException(string message) : base(message)
    {
    }

}