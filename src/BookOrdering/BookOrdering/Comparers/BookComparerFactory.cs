using br.fgv.BooksOrderer.Configuration;
using br.fgv.BooksOrderer.Model;

namespace br.fgv.BooksOrderer.Comparers
{
    public sealed class BookComparerFactory
    {
        public IComparer<Book> Create(OrderingConfiguration configuration)
        {
            if (configuration is null)
                throw new ArgumentNullException(nameof(configuration));

            var comparers = configuration.Criteria
                .Select(c => (IComparer<Book>)new AttributeComparer(c.Attribute, c.Direction))
                .ToList();

            return new CompositeBookComparer(comparers);
        }
    }
}
