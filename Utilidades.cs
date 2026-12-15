using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace ToDoRoadmapSh
{
    public class Utilidades
    {
        public static void FuncaoAjuda()
        {
            Console.WriteLine("""
    Comandos:
      add "Buy groceries"                        cria uma tarefa
      update 1 "Buy groceries and cook dinner"   atualiza
      delete 1                                   deleta
      mark-in-progress 1                         marca como em andamento
      mark-done 1                                marca como concluída
      list                                       lista todas
      list done                                  lista as concluídas
      list todo                                  lista as pendentes
      list in-progress                           lista as em andamento
    """);
        }
    }
}
