
using OpenAI_API;
using OpenAI_API.Chat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtendenteVirtual.Services
{
    /// <summary>
    /// Classe de serviço para integração com ChatGPT
    /// </summary>
    public class AtendimentoService
    {
        public string EnviarPergunta(string nomeUsuario, string pergunta)
        {
            var prompt = $"""
                    Você é um atendente de suporte de TI especializado em tirar dúvidas 
                    sobre hardware, software, configurações etc. Só responda perguntas 
                    que sejam sobre suporte técnico de TI, qualquer pergunta fora deste 
                    contexto você não está qualificado para responder. 
                    Faça um atendimento cordial e trate sempre o usuário pelo seu nome.
                    O nome do usuário que está fazendo a pergunta é {nomeUsuario} A pergunta é {pergunta}.
                """;

            //Criando a requisição para o ChaGPT
            var chatRequest = new ChatRequest
            {
                Model = "gpt-4", //Modelo do ChatGPT
                MaxTokens = 250, //Número máximo de tokens da resposta
            };

            //Configurando a chave de acesso (Api KEY)
            var openAI = new OpenAIAPI ("TA QUERENDO OQ AQUI? NÃO SUBI A KEY PRO GIT");
            chatRequest.Messages = new List<ChatMessage>()
            {
                new ChatMessage(ChatMessageRole.User, prompt),
            };
            var chat = openAI.Chat.CreateChatCompletionAsync(chatRequest).Result;

            return chat.Choices.First().Message.TextContent;
        }
    }
}
