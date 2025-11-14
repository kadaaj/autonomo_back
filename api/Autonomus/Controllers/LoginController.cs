using Autonomus.Business;
using Autonomus.Entities;
using Autonomus.Helper;
using Microsoft.AspNetCore.Mvc;

namespace Autonomus.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly LoginBO _loginBO;

        public LoginController()
        {
            _loginBO = new LoginBO();
        }

        // 🔹 Efetuar login
        [HttpPost]
        public IActionResult Post([FromBody] Login request)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Senha))
                    return BadRequest("Email e senha são obrigatórios.");

                var resultado = _loginBO.EfetuarLogin(request.Email, request.Senha, request.Tipo);

                if (resultado == null)
                    return Unauthorized("Credenciais inválidas.");

                // 🔸 Retorna o usuário sem a senha
                var usuarioSeguro = new
                {
                    IdUsuario = resultado.IdUsuario,
                    Email = resultado.Email,
                    Tipo = resultado.Tipo
                };

                return Ok(usuarioSeguro);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        // 🔹 Registrar novo login (criptografa a senha automaticamente)
        [HttpPost("registrar")]
        public IActionResult Registrar([FromBody] Login login)
        {
            try
            {
                if (login == null || string.IsNullOrEmpty(login.Email) || string.IsNullOrEmpty(login.Senha))
                    return BadRequest("Preencha todos os campos obrigatórios.");

                login.Senha = Criptografia.Criptografar(login.Senha);

                var idUsuario = _loginBO.InserirLogin(login);

                return Ok(new
                {
                    Mensagem = "Login criado com sucesso!",
                    IdUsuario = idUsuario
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro ao registrar login: {ex.Message}");
            }
        }

        // 🔹 Listar todos os logins (sem exibir as senhas)
        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                var lista = _loginBO.ObterLogins();

                // 🔸 Remove as senhas antes de retornar
                var listaSegura = lista.Select(l => new
                {
                    l.IdUsuario,
                    l.Email,
                    l.Tipo
                }).ToList();

                return Ok(listaSegura);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro ao listar logins: {ex.Message}");
            }
        }
    }
}
