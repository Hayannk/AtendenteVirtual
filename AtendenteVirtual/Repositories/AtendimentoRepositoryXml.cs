
using AtendenteVirtual.Entities;
using AtendenteVirtual.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace AtendenteVirtual.Repositories
{
    /// <summary>
    /// Implementação do repositório de atendimento para exportar XML
    /// </summary>
    public class AtendimentoRepositoryXml : IAtendimentoRepository
    {
        public void SalvarAtendimento(Atendimento atendimento)
        {
            var serializer = new XmlSerializer(typeof(Atendimento));
            using (var streamWriter = new StreamWriter($"C:\\temp\\atendimento_{atendimento.Id}.xml"))
            {
                serializer.Serialize(streamWriter, atendimento);
            }
        }
    }
}
