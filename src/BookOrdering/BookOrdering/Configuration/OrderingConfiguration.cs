namespace br.fgv.BooksOrderer.Configuration
{
    public sealed class OrderingConfiguration
    {
        public IReadOnlyList<SortCriterion> Criteria { get; }

        public OrderingConfiguration(IReadOnlyList<SortCriterion> criteria)
        {
            Criteria = criteria ?? throw new ArgumentNullException(nameof(criteria));
        }
    }
}
