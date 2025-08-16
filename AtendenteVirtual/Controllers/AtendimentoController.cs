using AtendenteVirtual.Entities;
using AtendenteVirtual.Interfaces;
using AtendenteVirtual.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtendenteVirtual.Controllers
{
    /// <summary>
    /// Controlador para entrada de dados de atendimento.
    /// </summary>
    public class AtendimentoController
    {
        /// <summary>
        /// Método para executar um atendimento.
        /// </summary>
        public void RealizarAtendimento()
        {
            Console.WriteLine("\nNOVO ATENDIMENTO (SUPORTE DE TI):\n");

            var atendimento = new Atendimento();

            Console.Write("INFORME O SEU NOME.....: ");
            atendimento.NomeUsuario = Console.ReadLine() ?? string.Empty;

            Console.Write("ESCREVA A SUA PERGUNTA.: ");
            atendimento.Pergunta = Console.ReadLine() ?? string.Empty;

            var atendimentoService = new AtendimentoService();

            atendimento.Resposta = atendimentoService
                .EnviarPergunta(atendimento.NomeUsuario, atendimento.Pergunta);

            Console.WriteLine("\nRESPOSTA: " + atendimento.Resposta);

            Console.WriteLine("\nCOMO DESEJA EXPORTAR ESSES DADOS?\n (1) XML OU (2) JSON.");
            var opcao = Console.ReadLine();
            IAtendimentoRepository? atendimentoRepository = null;
            switch(opcao)
            {
                case "1":
                    atendimentoRepository = new Repositories.AtendimentoRepositoryXml();
                    break;
                case "2":
                    atendimentoRepository = new Repositories.AtendimentoRepositoryJson();
                    break;
                default:
                    Console.WriteLine("\nOPÇÃO INVÁLIDA!.");
                    return;
            }
            atendimentoRepository?.SalvarAtendimento(atendimento);
            Console.WriteLine("\nATENDIMENTO SALVO COM SUCESSO!\n");
        }
    }
}
