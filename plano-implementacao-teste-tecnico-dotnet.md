# ✅ Checklist — Teste Técnico Estágio C#/.NET (Console + lógica manual)

> **Objetivo:** Entregar um repositório público com uma aplicação Console simples, legível, com cálculos manuais e README completo (incluindo “Uso de IA”).

MANDATÓRIO SEGUIR AS DIRETRIZES:
Queremos avaliar:
Capacidade de pensar logicamente
Clareza ao escrever código
Capacidade de explicar decisões

## 0. Preparação do ambiente (VS Code + Codex)

- [x] Abrir o VS Code na pasta onde ficará o projeto (ex: `teste-tecnico-dotnet`).
- [ ] Garantir que você tem:
  - [x] **.NET SDK 6+** instalado
  - [ ] Extensão **C# Dev Kit** (recomendado) ou C# (OmniSharp)
  - [ ] Extensão do **Codex** instalada e logada
- [x] Criar/abrir a pasta do projeto no VS Code.

### Verificações rápidas no terminal
```bash
dotnet --version
git --version
```

---

## 1. Inicializar repositório e projeto Console

- [x] Criar repositório git local
- [x] Criar solução e projeto console

### Comandos
```bash
git init
dotnet new sln -n TesteTecnico
dotnet new console -n TesteTecnico.Console
dotnet sln TesteTecnico.sln add TesteTecnico.Console/TesteTecnico.Console.csproj
```

- [x] Rodar para garantir que funciona:
```bash
dotnet run --project TesteTecnico.Console
```

### Commit
```bash
git add .
git commit -m "chore: bootstrap dotnet solution and console project"
```

---

## 2. Organizar estrutura mínima do projeto

**Objetivo:** legibilidade sem overengineering.

Sugestão dentro de `TesteTecnico.Console/`:

- `Models/Person.cs`
- `Services/PeopleProcessor.cs` (regras e cálculos)
- `Program.cs` (orquestração e prints)

- [x] Criar pastas e arquivos
- [x] Manter `Program.cs` simples (sem virar “tudo no Main”)

### Commit
```bash
git add .
git commit -m "chore: create basic folder structure (models/services)"
```

---

## 3. Implementar o modelo `Person`

Requisitos:
- `Name` (string)
- `Age` (int)
- Construtor `Person(string name, int age)`

- [x] Criar `Models/Person.cs`

### Commit
```bash
git add .
git commit -m "feat: add Person model"
```

---

## 4. Criar a lista fixa em memória (entrada de dados)

Requisito: lista fixa no código (sem input do usuário, sem arquivo, sem DB).

- [x] Em `Program.cs`, declarar `var people = new List<Person> { ... }` conforme enunciado.

### Commit
```bash
git add .
git commit -m "feat: add in-memory people seed list"
```

---

## 5. Implementar listagem de pessoas (print simples)

- [ ] Mostrar todas as pessoas no console (`Nome (idade)`)

### Commit
```bash
git add .
git commit -m "feat: list all people in console output"
```

---

## 6. Implementar filtro de maiores de idade (LINQ permitido)

Você pode usar `Where(p => p.Age >= 18)`.

- [ ] Exibir apenas maiores de idade

### Commit
```bash
git add .
git commit -m "feat: display adults (age >= 18)"
```

---

## 7. Implementar cálculos MANUAIS (sem LINQ proibido)

**Núcleo do teste.** Você deve calcular manualmente:

- [ ] Média de idade (somatório + contagem)
- [ ] Pessoa mais nova (comparações)
- [ ] Pessoa mais velha (comparações)

**Sem usar:** `Average`, `Max`, `Min`, `OrderBy`, `First`, `Last`, `Aggregate`.

Sugestão de abordagem:

- `int sum = 0;`
- `Person? youngest = null;`
- `Person? oldest = null;`
- Loop `foreach (var p in people)`:
  - somar idade
  - se `youngest == null || p.Age < youngest.Age` → atualizar
  - se `oldest == null || p.Age > oldest.Age` → atualizar
- `double average = (double)sum / people.Count;`

📌 Coloque isso em `Services/PeopleProcessor.cs` para manter o `Program.cs` limpo.

### Commit
```bash
git add .
git commit -m "feat: compute average, youngest and oldest manually (no linq shortcuts)"
```

---

## 8. Contar menores de idade

Pode ser manual (`if`) ou LINQ `Count`. Para ficar coerente com “lógica”, faça manual.

- [ ] Exibir quantidade de menores

### Commit
```bash
git add .
git commit -m "feat: count underage people"
```

---

## 9. Refinar a saída (legibilidade)

- [ ] Organizar prints com títulos:
  - “Lista de pessoas:”
  - “Maiores de idade:”
  - “Média de idade:”
  - “Pessoa mais nova/velha:”
  - “Quantidade de menores:”
- [ ] Garantir que `dotnet run` imprime tudo certo.

### Commit
```bash
git add .
git commit -m "style: improve console output readability"
```

---

## 10. Criar README completo (parte do teste)

Obrigatório no README:
- [ ] Como rodar
- [ ] Explicação do raciocínio
- [ ] Seção **“Uso de IA”** (obrigatório)

Estrutura sugerida:

- Título
- Requisitos (.NET 6+)
- Como executar
- O que foi implementado (itens do teste)
- Como os cálculos foram feitos (manual)
- Uso de IA (sim/não + para quê + o que você revisou/entendeu)

### Commit
```bash
git add README.md
git commit -m "docs: add README with reasoning and AI usage section"
```

---

## 11. Publicar no GitHub

- [ ] Criar repo público no GitHub
- [ ] Adicionar remote e subir `main`

### Comandos
```bash
git branch -M main
git remote add origin <URL_DO_REPO>
git push -u origin main
```

---

## Roteiro de prompts úteis para o Codex (opcional)

Use prompts curtos e objetivos, e revise tudo antes de aceitar:

1. **Estrutura**
   - “Sugira uma estrutura simples de console app em C# para este teste (Models/Services/Program).”

2. **Algoritmos manuais**
   - “Implemente os cálculos de média, mais velho e mais novo com foreach e variáveis acumuladoras (sem LINQ).”

3. **Saída no console**
   - “Sugira um formato de output legível para listar pessoas, maiores de idade e estatísticas.”

4. **README**
   - “Gere um README curto com como rodar, raciocínio e seção ‘Uso de IA’ (com texto honesto e simples).”
