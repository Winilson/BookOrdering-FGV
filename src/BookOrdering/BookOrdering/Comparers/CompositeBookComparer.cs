using br.fgv.BooksOrderer.Model;

namespace br.fgv.BooksOrderer.Comparers
{
    public sealed class CompositeBookComparer : IComparer<Book>
    {
        private readonly IReadOnlyList<IComparer<Book>> _comparers;

        public CompositeBookComparer(IReadOnlyList<IComparer<Book>> comparers)
        {
            if (comparers is null || comparers.Count == 0)
                throw new ArgumentException("É necessário pelo menos um comparador.", nameof(comparers));

            _comparers = comparers;
        }

        public int Compare(Book? x, Book? y)
        {
            foreach (var comparer in _comparers)
            {
                var result = comparer.Compare(x, y);
                if (result != 0)
                    return result;
            }

            return 0;
        }
    }
}
