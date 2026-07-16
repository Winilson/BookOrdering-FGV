namespace br.fgv.BooksOrderer.Exceptions
{
    public sealed class OrderingException : Exception
    {
        public OrderingException(string message) : base(message) { }

        public OrderingException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
