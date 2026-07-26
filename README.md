# Analise de Hierarquia Corporativa

Projeto pratico para exercitar estruturas de dados, recursao, testes automatizados e organizacao em camadas usando **.NET 8**, **C#** e **xUnit**.

## Cenario

Uma empresa precisa analisar sua estrutura hierarquica de departamentos. Cada departamento pode ter ate dois subdepartamentos diretos, formando uma arvore binaria.

O objetivo da atividade e implementar operacoes de analise sobre essa hierarquia, sem banco de dados, API web ou interface grafica. O foco esta em modelagem, algoritmos sobre arvores, separacao de responsabilidades e testes.

## Objetivos

Ao final da atividade, o projeto deve ser capaz de:

- Calcular a profundidade maxima da hierarquia.
- Contar o numero total de departamentos cadastrados.
- Identificar o departamento com maior numero de subordinados diretos.
- Validar os comportamentos principais com testes automatizados.
- Manter a organizacao em camadas de forma simples e clara.

## Stack

- .NET 8
- C#
- xUnit

## Estrutura do projeto

```text
CorporateHierarchy/
|-- CorporateHierarchy.sln
|-- src/
|   |-- CorporateHierarchy.Domain/
|   |-- CorporateHierarchy.Application/
|   `-- CorporateHierarchy.Console/
`-- tests/
    `-- CorporateHierarchy.Tests/
```

## Regras de comportamento

### Profundidade maxima

- Uma hierarquia vazia deve retornar `0`.
- Um unico departamento deve retornar `1`.
- Hierarquias com filhos e netos devem retornar a quantidade de niveis no maior caminho.

### Total de departamentos

- Uma hierarquia vazia deve retornar `0`.
- Um unico departamento deve retornar `1`.
- Todos os departamentos existentes na arvore devem ser considerados.

### Departamento com mais subordinados diretos

- Uma hierarquia vazia deve retornar `null`.
- Um departamento sem subordinados ainda pode ser retornado quando for o unico no sistema.
- Subordinados diretos sao apenas os filhos imediatos.
- Em caso de empate, mantenha uma estrategia de travessia consistente.

## Testes esperados

Os testes devem cobrir, no minimo:

- Hierarquia vazia.
- Hierarquia com um unico departamento.
- Arvore balanceada simples.
- Arvore desbalanceada.
- Arvore degenerada, semelhante a uma lista ligada.
- Contagem total em arvores simples e complexas.
- Departamento com maior numero de subordinados diretos.
- Empate entre departamentos com a mesma quantidade de subordinados diretos.

## Como executar

Na raiz da solution:

```bash
dotnet restore CorporateHierarchy.sln
dotnet build CorporateHierarchy.sln
dotnet test CorporateHierarchy.sln
dotnet run --project src/CorporateHierarchy.Console/CorporateHierarchy.Console.csproj
```

O criterio minimo de sucesso e a solution compilar sem erros e os testes passarem.

## Orientacoes

- Comece pelos casos mais simples.
- Desenhe a arvore antes de implementar os cenarios mais complexos.
- Pense nos casos base antes dos casos recursivos.
- Mantenha os testes pequenos, claros e independentes.
- Evite dependencias externas. A atividade deve rodar apenas com codigo local.
- Documente somente decisoes relevantes.

## Entrega esperada

A entrega deve conter:

- Solution .NET 8 compilando sem erros.
- Projetos separados por responsabilidade.
- Implementacao dos comportamentos solicitados.
- Testes automatizados passando.
- Console App executavel demonstrando o uso da aplicacao.
"# CorporateHierarchy" 
