# Teste Técnico — Estágio C# / .NET (Console)

Aplicação console simples para processar uma lista fixa de pessoas e exibir informações calculadas.

## Requisitos

- .NET SDK 8+ (enunciado permite .NET 6+)

## Como executar

```bash
dotnet run --project TesteTecnico.Console
```

## O que foi implementado

- Lista fixa em memória de pessoas (`Person`)
- Listagem de todas as pessoas (nome e idade)
- Exibição apenas de maiores de idade (18+)
- Cálculo e exibição de:
  - média de idade
  - pessoa mais nova
  - pessoa mais velha
- Exibição da quantidade de menores de idade

## Como os cálculos foram feitos (manual)

Os cálculos de média, pessoa mais nova, pessoa mais velha e quantidade de menores são feitos em `TesteTecnico.Console/Services/PeopleProcessor.cs` usando um `foreach` com:

- acumulador de soma (`ageSum`)
- contador de menores (`underageCount`)
- comparações para atualizar `youngest` e `oldest`

Observação: LINQ foi usado apenas para filtrar os maiores de idade na saída (permitido pelo enunciado). Não foram usadas funções prontas do LINQ para `Average/Max/Min/OrderBy/First/Last/Aggregate` nos cálculos.

## Uso de IA

Usei IA (Codex) como apoio para:

- sugerir uma estrutura simples do projeto (Models/Services/Program)
- validar as regras do enunciado e os commits por etapa

O código final foi revisado por mim e ajustado para garantir que os cálculos (média/mais novo/mais velho) fossem feitos manualmente, sem atalhos do LINQ.
