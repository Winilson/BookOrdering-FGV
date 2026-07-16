using br.fgv.BooksOrderer.Model;

/// <summary>
/// Os quatro livros exatos definidos no documento de casos de teste da avaliação.
/// A numeração (Livro1..Livro4) segue a mesma ordem do documento.
/// </summary>
internal static class LivrosDeTeste
{
    public static readonly Book Livro1 =
        new("Java How to Program", "Deitel & Deitel", 2007);

    public static readonly Book Livro2 =
        new("Patterns of Enterprise Application Architecture", "Martin Fowler", 2002);

    public static readonly Book Livro3 =
        new("Head First Design Patterns", "Elisabeth Freeman", 2004);

    public static readonly Book Livro4 =
        new("Internet & World Wide Web: How to Program", "Deitel & Deitel", 2007);

    /// <summary>Os quatro livros, na ordem original (de entrada) do documento.</summary>
    public static Book[] Todos() => new[] { Livro1, Livro2, Livro3, Livro4 };
}
