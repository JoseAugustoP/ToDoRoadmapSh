# ToDoRoadmapSh

Gerenciador de tarefas no terminal, feito em C#, baseado no desafio [Task Tracker](https://roadmap.sh/projects/task-tracker) do roadmap.sh. As tarefas são salvas em um arquivo JSON.

## Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Como executar

```bash
git clone https://github.com/JoseAugustoP/ToDoRoadmapSh.git
cd ToDoRoadmapSh
dotnet run --project ToDoRoadmapSh.csproj
```

O programa é interativo: digite os comandos quando ele pedir.

## Comandos

| Comando | O que faz |
|---|---|
| `help` | Mostra a ajuda |
| `add <descrição>` | Cria uma tarefa |
| `update <id> <descrição>` | Atualiza a descrição |
| `delete <id>` | Apaga a tarefa |
| `mark-in-progress <id>` | Marca como em andamento |
| `mark-done <id>` | Marca como concluída |
| `list` | Lista todas as tarefas |
| `list todo` | Lista as pendentes |
| `list done` | Lista as concluídas |

## Armazenamento

As tarefas ficam em `tarefas.json`, criado na pasta de onde o programa é executado. Cada tarefa tem ID, descrição, status e data de criação.

## Limitações conhecidas

- A descrição aceita apenas uma palavra.
- `update` não funciona corretamente quando há mais de uma tarefa.
- `list in-progress` não retorna resultados.
- IDs podem se repetir depois de apagar tarefas e reabrir o programa.
- Comandos sem o argumento obrigatório ou com ID não numérico encerram o programa com erro.
