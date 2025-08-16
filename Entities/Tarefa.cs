using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace trilha_net_desafio_api.Entities
{
    public class Tarefa
    {
        
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public DateOnly Data { get; set; }
        public EnumStatusTarefa Status { get; set; }

    }
}