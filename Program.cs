
using ToDoRoadmapSh;

Console.WriteLine("---------------------");
Console.WriteLine("GERENCIADOR DE TAREFAS");
Console.WriteLine("---------------------");
Console.WriteLine("Digite /help para ajuda.");

modelTarefa.Carregar();

while(true)
{
    Console.WriteLine("Digite o comando: ");
    string[] resposta = Console.ReadLine().Split();

    string comando = resposta[0];


    if (resposta.Length < 2)
    {
        if (comando.Contains("help"))
        {
            Utilidades.FuncaoAjuda();
            continue;
        }
                
    }

    switch (comando)
    {
        case "list":
            if (modelTarefa.listaTarefas.Count == 0)
                Console.WriteLine("Nenhuma tarefa registrada!");
            else
                modelTarefa.ListarTarefa(resposta.Length > 1 ? resposta[1] : "");
            break;

        case "add":
            modelTarefa.CriarTarefa(resposta[1]);
            break;

        case "update":
            modelTarefa.AtualizarTarefa(resposta[1],resposta[2]);
            break;

        case "delete":
            modelTarefa.DeletarTarefa(resposta[1]);
            break;

        case "mark-done":
            modelTarefa.MarcarComoFeita(resposta[1]);
            break;

        case "mark-in-progress":
            modelTarefa.MarcarComoFazer(resposta[1]);
            break;

        default:
            Console.WriteLine("Comando inválido!\nEm caso de dúvidas digite 'help'");
            break;

    }
    modelTarefa.Salvar();
}


