using Autonomus.Business;
using Autonomus.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Autonomus.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {

        [HttpPost(Name = "InserirChat")]
        public decimal Post(Chat mensagem)
        {
            ChatBO mensagens = new ChatBO();
            return mensagens.InserirChat(mensagem);
        }


        [HttpDelete(Name = "DeletarChat")]
        public void Delete(int idChat)
        {
            ChatBO mensagens = new ChatBO();
            mensagens.DeletarChat(idChat);
        }

        [HttpGet("{id}", Name = "ObterChatPorId")]
        public ActionResult<Chat> GetById(int id)
        {
            ChatBO mensagens = new ChatBO();
            var chat = mensagens.ObterChatPorId(id);

            if (chat == null)
            {
                return NotFound();
            }
            return Ok(chat);
        }

        [HttpGet("cliente/{idCliente}", Name = "ObterChatsPorCliente")]
        public ActionResult<List<Chat>> GetByCliente(int idCliente)
        {
            ChatBO mensagens = new ChatBO();
            var chats = mensagens.ObterChatsPorClienteId(idCliente);

            return Ok(chats);
        }

        [HttpGet("prestador/{idPrestador}", Name = "ObterChatsPorPrestador")]
        public ActionResult<List<Chat>> GetByPrestador(int idPrestador)
        {
            ChatBO mensagens = new ChatBO();
            var chats = mensagens.ObterChatsPorPrestadorId(idPrestador);

            return Ok(chats);
        }

        [HttpGet("cliente/{idCliente}/prestador/{idPrestador}", Name = "ObterChatsPorClienteEPrestador")]
        public ActionResult<List<Chat>> GetByClienteEPrestador(int idCliente, int idPrestador)
        {
            ChatBO mensagens = new ChatBO();
            var chats = mensagens.ObterChatsPorClienteEPrestador(idCliente, idPrestador);

            return Ok(chats); 
        }
    }
}
