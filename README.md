# Teste Técnico — Estágio C# / .NET

Aplicação console para processar uma lista de pessoas e calcular informações como maiores de idade, média de idade, pessoa mais velha e mais nova.

---

## Requisitos

- .NET SDK 6 ou superior  
  > Desenvolvido e testado com .NET 8.0

---

## Como executar

Na raiz do repositório:

```bash
dotnet run --project TesteTecnico.Console
```

Ou entrando na pasta do projeto:

```bash
cd TesteTecnico.Console
dotnet run
```

---

## O que foi implementado

✅ Lista fixa de pessoas em memória (`Person`)  
✅ Listagem de todas as pessoas  
✅ Filtro de maiores de idade (18+) - único local onde usei LINQ  
✅ Cálculos manuais de:
  - Média de idade
  - Pessoa mais nova
  - Pessoa mais velha  
  - Contagem de menores de idade

---

## Raciocínio e Decisões de Implementação

Organizei o projeto em três camadas simples:

1. **Model (`Person`)**: classe básica com Name e Age
2. **Service (`PeopleProcessor`)**: toda a lógica de processamento
3. **Program**: coordenação e exibição dos resultados

### Como implementei os cálculos manuais:

Os cálculos estão implementados em `TesteTecnico.Console/Services/PeopleProcessor.cs` utilizando:

- **Média de idade**: acumulador de soma ÷ quantidade de pessoas
- **Pessoa mais velha/nova**: comparação iterativa com `if`, iniciando pela primeira pessoa
- **Menores de idade**: contador incrementado quando `Age < 18`

Toda a lógica usa apenas `foreach`, variáveis acumuladoras e condicionais, sem `Max`, `Min`, `Average` ou similares do LINQ.

**Observação:** o LINQ foi utilizado apenas para operações simples de filtragem (por exemplo, listagem de pessoas maiores de idade), conforme permitido pelo enunciado.

---

## Uso de IA

**Sim, utilizei IA como ferramenta de apoio.**

**ChatGPT:**
- Planejar a estrutura do projeto (Models/Services/Program)

**Codex (VS Code):**
- Auxiliar na criação da estrutura inicial do projeto e configuração do sistema
- Autocompletar código durante a implementação

**O que a IA executou diretamente:**
- Criação da estrutura básica dos arquivos e configuração inicial do sistema

**O que fiz manualmente com auxílio da IA:**
- Lógica dos cálculos (média, mais velha/mais nova, contagem)
- Commits de cada etapa do processo (usei IA para auxílio no texto das mensagens)

**O que fiz manualmente sem auxílio da IA:**
- Validação da configuração do sistema (execução local, build, run e verificação da saída no console)
- Testes e ajustes do código

**Compreensão:**
Todos os arquivos do projeto, especialmente os algoritmos, foram revisados por mim. Compreendo completamente a lógica implementada usando `foreach`, acumuladores e condicionais, sem uso de funções prontas do LINQ como `Max`, `Min` ou `Average`.

---
## Saída do Programa

Resultado da execução com `dotnet run`:

![Saída do terminal](docs/saida-terminal.png)