using Autonomus.Business;
using Autonomus.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Autonomus.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublicacaoClienteController : ControllerBase
    {
        [HttpPost(Name = "InserirPublicacaoCliente")]
        public void Post(PublicacaoClienteCompleta publicacao)
        {
            PublicacaoClienteBO publicacaoClienteBO = new PublicacaoClienteBO();
            PublicacaoClienteSubcategoriaBO publicacaoClienteSubcategoriaBO = new PublicacaoClienteSubcategoriaBO();

            decimal idPublicacao = publicacaoClienteBO.InserirPublicacaoCliente(publicacao.PublicacaoCliente);

            foreach (var item in publicacao.PublicacaoClienteSubcategorias)
            {
                item.IdPublicacaoCliente = Convert.ToInt32(idPublicacao);
                publicacaoClienteSubcategoriaBO.InserirSubcategoriaCliente(item);
            }
        }

        [HttpPut(Name = "AtualizarPublicacaoCliente")]
        public void Put(PublicacaoClienteCompleta publicacao)
        {
            PublicacaoClienteBO publicacaoClienteBO = new PublicacaoClienteBO();
            PublicacaoClienteSubcategoriaBO publicacaoClienteSubcategoriaBO = new PublicacaoClienteSubcategoriaBO();

            publicacaoClienteBO.AtualizarPublicacaoCliente(publicacao.PublicacaoCliente);
            publicacaoClienteBO.DeletarPublicacaoClienteRelacoes(publicacao.PublicacaoCliente);
            decimal idPublicacao = publicacao.PublicacaoCliente.IdPublicacaoCliente;

            foreach (var item in publicacao.PublicacaoClienteSubcategorias)
            {
                item.IdPublicacaoCliente = Convert.ToInt32(idPublicacao);
                publicacaoClienteSubcategoriaBO.InserirSubcategoriaCliente(item);
            }
        }

        [HttpDelete(Name = "DeletarPublicacaoCliente")]
        public void Delete(decimal idCliente)
        {
            PublicacaoClienteBO publicacaoClienteBO = new PublicacaoClienteBO();
            PublicacaoClienteSubcategoriaBO publicacaoClienteSubcategoriaBO = new PublicacaoClienteSubcategoriaBO();


            publicacaoClienteSubcategoriaBO.DeletarSubcategoriaCliente(Convert.ToInt32(idCliente));

            publicacaoClienteBO.DeletarPublicacaoCliente(Convert.ToInt32(idCliente));
        }

        [HttpGet(Name = "ObterTodasPublicacoesCliente")]
        public ActionResult<List<PublicacaoClienteCompleta>> Get()
        {
            PublicacaoClienteBO publicacaoClienteBO = new PublicacaoClienteBO();
            PublicacaoClienteSubcategoriaBO publicacaoClienteSubcategoriaBO = new PublicacaoClienteSubcategoriaBO();

            List<PublicacaoCliente> publicacoesPrincipais = publicacaoClienteBO.ObterPublicacaoCliente();

            List<PublicacaoClienteSubcategoria> todasSubcategorias = publicacaoClienteSubcategoriaBO.ObterSubcategoriaCliente();

            List<PublicacaoClienteCompleta> publicacoesCompletas = new List<PublicacaoClienteCompleta>();

            foreach (var pubPrincipal in publicacoesPrincipais)
            {
                int idPublicacao = Convert.ToInt32(pubPrincipal.IdPublicacaoCliente);

                PublicacaoClienteCompleta publicacaoCompleta = new PublicacaoClienteCompleta
                {
                    PublicacaoCliente = pubPrincipal,
                    PublicacaoClienteSubcategorias = todasSubcategorias
                        .Where(s => s.IdPublicacaoCliente == idPublicacao).ToList()
                };

                publicacoesCompletas.Add(publicacaoCompleta);
            }
            return Ok(publicacoesCompletas);
        }
    }
}
