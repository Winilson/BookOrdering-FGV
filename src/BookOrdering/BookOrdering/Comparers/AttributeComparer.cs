using br.fgv.BooksOrderer.Configuration;
using br.fgv.BooksOrderer.Exceptions;
using br.fgv.BooksOrderer.Model;
using System.Collections;
using System.Reflection;

namespace br.fgv.BooksOrderer.Comparers
{
    public sealed class AttributeComparer : IComparer<Book>
    {
        private readonly PropertyInfo _property;
        private readonly SortDirection _direction;

        public AttributeComparer(string attribute, SortDirection direction)
        {
            _property = ResolveProperty(attribute);
            _direction = direction;
        }

        public int Compare(Book? x, Book? y)
        {
            if (ReferenceEquals(x, y)) return 0;
            if (x is null) return _direction == SortDirection.Ascending ? -1 : 1;
            if (y is null) return _direction == SortDirection.Ascending ? 1 : -1;

            var left = _property.GetValue(x);
            var right = _property.GetValue(y);

            var result = Comparer.Default.Compare(left, right);
            return _direction == SortDirection.Ascending ? result : -result;
        }

        private static PropertyInfo ResolveProperty(string attribute)
        {
            var property = typeof(Book).GetProperty(
                attribute,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (property is null)
                throw new OrderingException(
                   $"O atributo de ordenação '{attribute}' não é uma propriedade de Book. " +
                   $"Atributos válidos: {string.Join(", ", ValidAttributeNames())}.");

            return property;
        }

        private static IEnumerable<string> ValidAttributeNames() =>
            typeof(Book)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Select(p => p.Name);
    }
}
