using Carro.Contexts;
using Carro.Interface;
using Carro.Models;

namespace Carro.Repository
{
   
        public class UsuarioRepository : IUsuarioRepository
        {
            private readonly ConcessionariaContext _context;

            public UsuarioRepository(ConcessionariaContext context)
            {
            
                _context = context;
            }

            public Usuario? BuscarPorEmaileSenha (string email, string senha)
            {
                return _context.Usuario.FirstOrDefault(u => u.Email == email && u.Senha == senha);
            }
            
            
        }
    }


