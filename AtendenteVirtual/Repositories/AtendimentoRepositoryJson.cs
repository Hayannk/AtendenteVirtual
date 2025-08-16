using AtendenteVirtual.Entities;
using AtendenteVirtual.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtendenteVirtual.Repositories
{
    public class AtendimentoRepositoryJson : IAtendimentoRepository
    {
        public void SalvarAtendimento(Atendimento atendimento)
        {
            //serializar os dados do atendimento em formato JSON
            var json = JsonConvert.SerializeObject(atendimento, Formatting.Indented);
            using (var streamWriter = new StreamWriter($"c:\\temp\\atendimento_{atendimento.Id}.json"))
            {
                streamWriter.WriteLine(json);      
            }
        }
    }
}
