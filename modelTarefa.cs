using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Formats.Tar;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ToDoRoadmapSh
{
    public class modelTarefa
    {
        public class Tarefa
        {
            private static int proximoId = 1;

            public int Id { get; set; }
            public string Descricao { get; set; }
            public string Status { get; set; }
            public string dataCriada { get; set; }
            public string dataUtilizadaUltimaVez { get; set; }

            public Tarefa()
            {
                Id = proximoId;
                proximoId++;
                Status = "ToDo";
            }

        }
        private const string Arquivo = "tarefas.json";

        public static void Salvar()
        {
            var opcoes = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(Arquivo, JsonSerializer.Serialize(listaTarefas, opcoes));
        }

        public static void Carregar()
        {
            if (!File.Exists(Arquivo)) return;

            string json = File.ReadAllText(Arquivo);
            var tarefas = JsonSerializer.Deserialize<List<Tarefa>>(json);

            listaTarefas.Clear();
            if (tarefas != null)
                listaTarefas.AddRange(tarefas);
        }


        public static List<Tarefa> listaTarefas = new List<Tarefa>();
        public static void CriarTarefa(string resposta)
        {
            if (string.IsNullOrEmpty(resposta)) { 
                Console.WriteLine("Digite um nome válido!");
                return;
            }    
            string NomeTarefa = resposta.Trim(' ', '"');

            Tarefa tarefa = new Tarefa();

            tarefa.Descricao = NomeTarefa;
            tarefa.dataCriada = DateTime.Today.ToShortDateString();
            listaTarefas.Add(tarefa);
            Console.WriteLine($"Tarefa {tarefa.Id} criada!");
        }

        public static void AtualizarTarefa(string numTarefa, string NovaDescricao)
        {

            foreach (Tarefa t in listaTarefas)
            {
                if (Convert.ToInt16(numTarefa) == t.Id)
                {
                    t.Descricao = NovaDescricao;
                    Console.WriteLine("Tarefa atualizada!");
                }
                else
                {
                    Console.WriteLine("Tarefa não encontrada!");
                    return;
                }

            }

        }

        public static void DeletarTarefa(string numTarefa)
        {

            foreach (Tarefa t in listaTarefas.ToList())
            {
                if (Convert.ToInt16(numTarefa) == t.Id)
                {
                    listaTarefas.Remove(t);
                    Console.WriteLine("Tarefa deletada!");
                }

            }
        }

        public static void MarcarComoFeita(string numTarefa)
        {
            foreach(Tarefa t in listaTarefas)
            {
                if(Convert.ToInt16(numTarefa) == t.Id)
                {
                    t.Status = "Done";
                    Console.WriteLine("Tarefa marcada como feita!");
                }
            }
        }

        public static void MarcarComoFazer(string numTarefa)
        {
            foreach (Tarefa t in listaTarefas)
            {
                if (Convert.ToInt16(numTarefa) == t.Id)
                {
                    t.Status = "InProgress";
                    Console.WriteLine("Tarefa marcada como a fazer!");
                }
            }

        }

        public static void ListarTarefa(string status)
        {
            foreach(Tarefa t in listaTarefas)
            {

                if (status == "" || t.Status.ToLower() == status)
                    Console.WriteLine($"Tarefa:{t.Id}\nDescrição:{t.Descricao}\nStatus:{t.Status}\n");

            }

        }
    }
}

