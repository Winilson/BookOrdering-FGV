using br.fgv.BooksOrderer.Configuration;
using br.fgv.BooksOrderer.Exceptions;
using System.Text;

namespace Tests
{
    /// <summary>
    /// Confirma que o comportamento de ordenação é dirigido inteiramente pelo arquivo
    /// de configuração (o "Requisito Especial" central da avaliação) e que uma
    /// configuração malformada falha de maneira clara.
    /// </summary>
    public sealed class TestesConfiguracaoJson
    {
        private static Stream Json(string conteudo) =>
            new MemoryStream(Encoding.UTF8.GetBytes(conteudo));

        [Fact]
        public void Parse_PreservaAOrdemDosCriterios()
        {
            var provider = new JsonOrderingConfigurationProvider();

            var config = provider.Parse(Json("""
        {
          "criteria": [
            { "attribute": "EditionYear", "direction": "Descending" },
            { "attribute": "Title", "direction": "Ascending" }
          ]
        }
        """));

            Assert.Equal(2, config.Criteria.Count);
            Assert.Equal("EditionYear", config.Criteria[0].Attribute);
            Assert.Equal(SortDirection.Descending, config.Criteria[0].Direction);
            Assert.Equal("Title", config.Criteria[1].Attribute);
            Assert.Equal(SortDirection.Ascending, config.Criteria[1].Direction);
        }

        [Fact]
        public void Parse_CriteriosVazios_Lanca()
        {
            var provider = new JsonOrderingConfigurationProvider();

            Assert.Throws<OrderingException>(() =>
                provider.Parse(Json("""{ "criteria": [] }""")));
        }

        [Fact]
        public void Parse_DirecaoDesconhecida_Lanca()
        {
            var provider = new JsonOrderingConfigurationProvider();

            Assert.Throws<OrderingException>(() =>
                provider.Parse(Json("""
            { "criteria": [ { "attribute": "Title", "direction": "sideways" } ] }
            """)));
        }

        [Fact]
        public void Parse_JsonInvalido_Lanca()
        {
            var provider = new JsonOrderingConfigurationProvider();

            Assert.Throws<OrderingException>(() =>
                provider.Parse(Json("{ not json")));
        }

        [Fact]
        public void Load_ArquivoInexistente_Lanca()
        {
            var provider = new JsonOrderingConfigurationProvider();

            Assert.Throws<OrderingException>(() =>
                provider.Load("/no/such/file.json"));
        }
    }
}
