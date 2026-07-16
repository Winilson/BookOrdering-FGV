using br.fgv.BooksOrderer.Exceptions;
using System.Text.Json;

namespace br.fgv.BooksOrderer.Configuration
{
    public sealed class JsonOrderingConfigurationProvider
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        public OrderingConfiguration Load(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("O caminho de configuração deve ser informado.", nameof(filePath));

            if (!File.Exists(filePath))
                throw new OrderingException($"Arquivo de configuração não encontrado: '{filePath}'.");

            try
            {
                using var stream = File.OpenRead(filePath);
                return Parse(stream);
            }
            catch (OrderingException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new OrderingException($"Falha ao ler a configuração '{filePath}'.", ex);
            }
        }

        public OrderingConfiguration Parse(Stream stream)
        {
            OrderingFile? file;
            try
            {
                file = JsonSerializer.Deserialize<OrderingFile>(stream, Options);
            }
            catch (JsonException ex)
            {
                throw new OrderingException("Não é um JSON válido.", ex);
            }

            if (file?.Criteria is null || file.Criteria.Count == 0)
                throw new OrderingException("A configuração de ordenação deve definir pelo menos um critério.");

            var criteria = new List<SortCriterion>(file.Criteria.Count);
            foreach (var raw in file.Criteria)
            {
                if (string.IsNullOrWhiteSpace(raw.Attribute))
                    throw new OrderingException("Cada critério deve especificar um “attribute” não vazio.");

                if (!Enum.TryParse<SortDirection>(raw.Direction, ignoreCase: true, out var direction))
                    throw new OrderingException(
                        $"Direção de ordenação desconhecida '{raw.Direction}' para o atributo '{raw.Attribute}'. " +
                          "Use 'Ascending' ou 'Descending'.");

                criteria.Add(new SortCriterion(raw.Attribute, direction));
            }

            return new OrderingConfiguration(criteria);
        }

        private sealed class OrderingFile
        {
            public List<CriterionDto>? Criteria { get; set; }
        }

        private sealed class CriterionDto
        {
            public string? Attribute { get; set; }
            public string Direction { get; set; } = "Ascending";
        }
    }

}
