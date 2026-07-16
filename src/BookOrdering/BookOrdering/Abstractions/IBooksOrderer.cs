using br.fgv.BooksOrderer.Model;

namespace br.fgv.BooksOrderer.Abstractions
{
    public interface IBooksOrderer
    {
        IReadOnlyList<Book> Order(IEnumerable<Book> books);
    }
}
