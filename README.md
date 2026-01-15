# Teste Técnico — Estágio C# / .NET

Aplicação console para processar uma lista de pessoas e calcular informações usando lógica manual (sem atalhos do LINQ).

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
✅ Filtro de maiores de idade (18+)  
✅ Cálculos manuais de:
  - Média de idade
  - Pessoa mais velha  
  - Pessoa mais nova
✅ Contagem de menores de idade

---

## “Raciocínio e Decisões de Implementação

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

**Utilização de IA como ferramenta de apoio.**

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

**Compreensão e observações finais:**
Todos os arquivos do projeto, especialmente os algoritmos, foram revisados por mim.

---

## Exemplo de Saída

```
Lista de pessoas:
- Ana (22)
- Bruno (17)
- Carlos (30)
- Diana (15)
- Eduardo (45)

Maiores de idade:
- Ana
- Carlos
- Eduardo

Estatísticas:
Média de idade: 25.8
Pessoa mais velha: Eduardo (45)
Pessoa mais nova: Diana (15)

Quantidade de menores de idade: 2
```

---
