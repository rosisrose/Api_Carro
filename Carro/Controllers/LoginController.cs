using Carro.DTO;
using Carro.Models;
using Carro.Repository;
using Carro.Interface;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;


namespace Carro.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IUsuarioRepository _UsuarioRepository;
        private readonly IConfiguration _configuration;

        public LoginController(IUsuarioRepository usuarioRepository, IConfiguration configuration)
        {
            _UsuarioRepository = usuarioRepository;
            _configuration = configuration;
        }

        [HttpPost]
        public IActionResult LoginUsuario(Login login)

        { //validar se i usuario existe
            Usuario? usuario = _UsuarioRepository.BuscarPorEmaileSenha(login.Email, login.Senha);

            //se exixtir criar um token
            //claims
            var claims = new List<Claim>
            {
                new Claim ("id",usuario.IdUsuario.ToString()),
                new Claim ("tipo", usuario.Perfil)
            };

            // chave secreta
            var chave = new SymmetricSecurityKey(Encoding.UTF8.Getbytes(_configuration["jwt:Chave"]));
            return Ok(login);
        }



    }
}
