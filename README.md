# Serviço de Ordenação de Livros — Avaliação Técnica FGV

Serviço em **.NET 8 / C#** que ordena livros por um ou mais atributos
(`Title`, `AuthorName`, `EditionYear`), cada um com direção ascendente ou
descendente, **totalmente configurável por arquivo externo, sem alterar código**.

## Requisitos

- .NET 8 SDK (`dotnet --version` deve mostrar `8.x`)

## Como executar

```bash
# Na raiz do projeto (onde está BookOrdering.sln)

# 1) Rodar todos os testes (cobre todos os casos do documento de teste)
dotnet test

# 2) Rodar a demonstração de console
dotnet run --project src/BookOrdering.ConsoleApp
```

## Como mudar a ordenação (sem recompilar)

Edite `src/BookOrdering.ConsoleApp/ordering.config.json`. A ordem dos critérios
importa: o primeiro é a chave primária, os seguintes são desempates.

```json
{
  "criteria": [
    { "attribute": "EditionYear", "direction": "Descending" },
    { "attribute": "Title",       "direction": "Ascending"  }
  ]
}
```

Atributos válidos são as propriedades públicas de `Book`. Adicionar um novo
atributo ordenável = adicionar uma propriedade em `Book` e nomeá-la aqui.
Nenhuma mudança no motor de ordenação é necessária.

## Estrutura

```
src/
  BookOrdering/                 # biblioteca (contrato + implementação)
    Abstractions/IBooksOrderer.cs
    Model/Book.cs
    Configuration/             # OrderingConfiguration, SortCriterion, provider JSON
    Comparers/                 # AttributeComparer, CompositeBookComparer, factory
    Service/BooksOrderer.cs
    Exceptions/OrderingException.cs
  BookOrdering.ConsoleApp/      # demonstração executável + ordering.config.json
tests/
  BookOrdering.Tests/           # xUnit — todos os casos de teste do enunciado
Documento-de-Projeto.docx       # documento de projeto + diagrama UML
```

## Decisões de projeto

Descritas em detalhe no `Documento-de-Projeto.docx`. Em resumo:

- **Configuração como lista ordenada** de critérios (chave primária + desempates).
- **Composite Comparer**: cada atributo é um comparador pequeno; um composto os encadeia.
- **Reflection** para resolver atributos por nome → extensível sem tocar no motor.
- **Ordenação estável** (`OrderBy`) para reproduzir os empates dos casos de teste.
- **Desacoplamento**: a interface pública não expõe nenhum detalhe de implementação.
```
