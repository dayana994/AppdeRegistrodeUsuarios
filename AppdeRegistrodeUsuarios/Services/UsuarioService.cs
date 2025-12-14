using AppdeRegistrodeUsuarios.Models;

namespace AppdeRegistrodeUsuarios.Services
{
    public class UsuarioService
    {
        private readonly List<Usuario> _usuarios = new();
        private int _nextId = 1;

        public List<Usuario> ObtenerTodos()
        {
            return _usuarios.ToList();
        }

        public Usuario? ObtenerPorId(int id)
        {
            return _usuarios.FirstOrDefault(u => u.Id == id);
        }

        public Usuario? ObtenerPorEmail(string email)
        {
            return _usuarios.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public Usuario Registrar(Usuario usuario)
        {
            usuario.Id = _nextId++;
            usuario.FechaRegistro = DateTime.Now;
            _usuarios.Add(usuario);
            return usuario;
        }

        public int Contar()
        {
            return _usuarios.Count;
        }
    }
}

