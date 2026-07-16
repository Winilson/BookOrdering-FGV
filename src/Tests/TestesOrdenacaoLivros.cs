using br.fgv.BooksOrderer.Comparers;
using br.fgv.BooksOrderer.Configuration;
using br.fgv.BooksOrderer.Exceptions;
using br.fgv.BooksOrderer.Model;
using br.fgv.BooksOrderer.Service;

/// <summary>
/// Verifica o serviço de ordenação contra todos os casos do documento de casos
/// de teste da avaliação, além dos casos de borda (conjunto nulo / vazio).
/// </summary>
public sealed class TestesOrdenacaoLivros
{
    private static BooksOrderer OrdenadorPara(params SortCriterion[] criterios)
    {
        var config = new OrderingConfiguration(criterios);
        var comparador = new BookComparerFactory().Create(config);
        return new BooksOrderer(comparador);
    }

    private static SortCriterion Asc(string atributo) => new(atributo, SortDirection.Ascending);
    private static SortCriterion Desc(string atributo) => new(atributo, SortDirection.Descending);

    [Fact] // Documento de teste: "Título ascendente" → Livros 3, 4, 1, 2
    public void TituloAscendente_ProduzOrdemEsperada()
    {
        var ordenador = OrdenadorPara(Asc("Title"));

        var resultado = ordenador.Order(LivrosDeTeste.Todos());

        Assert.Equal(
            new[] { LivrosDeTeste.Livro3, LivrosDeTeste.Livro4, LivrosDeTeste.Livro1, LivrosDeTeste.Livro2 },
            resultado);
    }

    [Fact] // Documento de teste: "Autor ascendente" → Livros 1, 4, 3, 2
    public void AutorAscendente_ProduzOrdemEsperada()
    {
        // Livro1 e Livro4 têm o mesmo autor ("Deitel & Deitel"); uma ordenação
        // estável preserva a ordem de entrada (1 antes de 4), que é o esperado.
        var ordenador = OrdenadorPara(Asc("AuthorName"));

        var resultado = ordenador.Order(LivrosDeTeste.Todos());

        Assert.Equal(
            new[] { LivrosDeTeste.Livro1, LivrosDeTeste.Livro4, LivrosDeTeste.Livro3, LivrosDeTeste.Livro2 },
            resultado);
    }

    [Fact] // Documento de teste: "Edição descendente" → Livros 4, 1, 3, 2
    public void EdicaoDescendente_ProduzOrdemEsperada()
    {
        // Livro1 e Livro4 têm a mesma edição (2007). O esperado coloca o 4 antes
        // do 1, então é necessário um desempate por título (Internet... < Java...).
        var ordenador = OrdenadorPara(Desc("EditionYear"), Asc("Title"));

        var resultado = ordenador.Order(LivrosDeTeste.Todos());

        Assert.Equal(
            new[] { LivrosDeTeste.Livro4, LivrosDeTeste.Livro1, LivrosDeTeste.Livro3, LivrosDeTeste.Livro2 },
            resultado);
    }

    [Fact] // Documento de teste: "Nulo" → deve lançar OrderingException
    public void ConjuntoNulo_LancaOrderingException()
    {
        var ordenador = OrdenadorPara(Asc("Title"));

        Assert.Throws<OrderingException>(() => ordenador.Order(null!));
    }

    [Fact] // Documento de teste: "(conjunto vazio)" → "(conjunto vazio)"
    public void ConjuntoVazio_RetornaVazio()
    {
        var ordenador = OrdenadorPara(Asc("Title"));

        var resultado = ordenador.Order(Array.Empty<Book>());

        Assert.Empty(resultado);
    }

    [Fact]
    public void Ordenar_NaoAlteraEntradaOriginal()
    {
        var entrada = LivrosDeTeste.Todos();
        var copia = (Book[])entrada.Clone();

        OrdenadorPara(Asc("Title")).Order(entrada);

        Assert.Equal(copia, entrada); // o array original permanece intacto
    }

    [Fact]
    public void AtributoInexistente_LancaOrderingException()
    {
        Assert.Throws<OrderingException>(() => OrdenadorPara(Asc("Publisher")));
    }
}
