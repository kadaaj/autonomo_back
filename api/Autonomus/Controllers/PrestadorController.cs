using Autonomus.Business;
using Autonomus.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Autonomus.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PrestadorController : ControllerBase
    {
        // BO usado em todos os métodos
        private readonly PrestadorBO _prestadorBO;

        public PrestadorController()
        {
            _prestadorBO = new PrestadorBO();
        }

        // GET /Prestador
        [HttpGet(Name = "ObterPrestador")]
        public ActionResult<List<Prestador>> Get()
        {
            var lista = _prestadorBO.ObterPrestador();
            return Ok(lista);
        }

        // POST /Prestador
        [HttpPost(Name = "InserirPrestador")]
        public ActionResult<decimal> Post([FromBody] Prestador prestador)
        {
            var idGerado = _prestadorBO.InserirPrestador(prestador);
            return Ok(idGerado);
        }

        // PUT /Prestador
        [HttpPut(Name = "AtualizarPrestador")]
        public ActionResult Put([FromBody] Prestador prestador)
        {
            _prestadorBO.AtualizarPrestador(prestador);
            return Ok(new { message = "Prestador atualizado com sucesso!" });
        }

        // DELETE /Prestador?idPrestador=1
        [HttpDelete(Name = "DeletarPrestador")]
        public ActionResult Delete(int idPrestador)
        {
            _prestadorBO.DeletarPrestador(idPrestador);
            return Ok(new { message = "Prestador deletado com sucesso!" });
        }
    }
}
