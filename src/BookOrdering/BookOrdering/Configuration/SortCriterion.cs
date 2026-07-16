namespace br.fgv.BooksOrderer.Configuration
{
    public sealed class SortCriterion
    {
        public string Attribute { get; }
        public SortDirection Direction { get; }

        public SortCriterion(string attribute, SortDirection direction)
        {
            if (string.IsNullOrWhiteSpace(attribute))
                throw new ArgumentException("O atributo de ordenação deve ser informado.", nameof(attribute));

            Attribute = attribute;
            Direction = direction;
        }
    }
}
