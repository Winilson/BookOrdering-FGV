namespace br.fgv.BooksOrderer.Model
{
    public sealed class Book
    {
        public string Title { get; }
        public string AuthorName { get; }
        public int EditionYear { get; }

        public Book(string title, string authorName, int editionYear)
        {
            Title = title;
            AuthorName = authorName;
            EditionYear = editionYear;
        }

        public override string ToString() => $"{Title} / {AuthorName} / {EditionYear}";
    }
}
