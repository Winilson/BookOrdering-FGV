using br.fgv.BooksOrderer.Exceptions;
using br.fgv.BooksOrderer.Model;
using br.fgv.BooksOrderer.Service;

var configPath = Path.Combine(AppContext.BaseDirectory, "ordering.config.json");

var books = new[]
{
    new Book("Java How to Program", "Deitel & Deitel", 2007),                                  // 1
    new Book("Patterns of Enterprise Application Architecture", "Martin Fowler", 2002),        // 2
    new Book("Head First Design Patterns", "Elisabeth Freeman", 2004),                         // 3
    new Book("Internet & World Wide Web: How to Program", "Deitel & Deitel", 2007),            // 4
};

try
{
    var orderer = BooksOrderer.FromConfigurationFile(configPath);
    var ordered = orderer.Order(books);

    Console.WriteLine($"Configuração da ordenação: {configPath}");
    Console.WriteLine("Resultado da Ordenação:");
    foreach (var book in ordered)
        Console.WriteLine($"  - {book}");
}
catch (OrderingException ex)
{
    Console.Error.WriteLine($"A Ordenação falhou: {ex.Message}");
    Environment.ExitCode = 1;
}