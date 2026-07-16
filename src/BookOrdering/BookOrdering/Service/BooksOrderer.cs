using br.fgv.BooksOrderer.Abstractions;
using br.fgv.BooksOrderer.Comparers;
using br.fgv.BooksOrderer.Configuration;
using br.fgv.BooksOrderer.Exceptions;
using br.fgv.BooksOrderer.Model;

namespace br.fgv.BooksOrderer.Service
{
    public sealed class BooksOrderer : IBooksOrderer
    {
        private readonly IComparer<Book> _comparer;

        public BooksOrderer(IComparer<Book> comparer)
        {
            _comparer = comparer ?? throw new ArgumentNullException(nameof(comparer));
        }

        public static BooksOrderer FromConfigurationFile(string configPath)
        {
            var configuration = new JsonOrderingConfigurationProvider().Load(configPath);
            var comparer = new BookComparerFactory().Create(configuration);
            return new BooksOrderer(comparer);
        }

        public IReadOnlyList<Book> Order(IEnumerable<Book> books)
        {
            if (books is null)
                throw new OrderingException("O conjunto de livros a serem solicitados não pode ser nulo.");

            try
            {
                return books
                    .OrderBy(book => book, _comparer)
                    .ToList();
            }
            catch (OrderingException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new OrderingException("Falha ao solicitar os livros", ex);
            }
        }
    }
}
