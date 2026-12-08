using Carro.Models;

namespace Carro.Interface
{
    public interface IUsuarioRepository
    {

       Usuario? BuscarPorEmaileSenha(string email, string senha);

    }
}
