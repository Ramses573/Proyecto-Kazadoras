using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class LogicaUsuarios
    {
        private GestorUsuarios gestorUsuarios;

        public LogicaUsuarios()
        {
            gestorUsuarios = new GestorUsuarios();
        }

        public void RegistrarUsuario(Usuario usuario)
        {
            if (usuario == null)
                throw new ArgumentNullException(nameof(usuario));

            ValidarContrasenia(usuario.Contrasenia);
            ValidarUsuario(usuario);
            try
            {
                var usuarioExistente = gestorUsuarios.BuscarPorIdentificacion(usuario.Identificacion);
                if (usuarioExistente != null)
                {
                    throw new Exception("Ya existe un usuario con esta identificación");
                }

                if (gestorUsuarios.ExisteNombreUsuario(usuario.NombreUsuario))
                {
                    throw new Exception("Ya existe un usuario con ese nombre de usuario");
                }

                gestorUsuarios.GuardarUsuario(usuario);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }

        public List<Usuario> ObtenerTodosUsuarios()
        {
            try
            {
                var usuarios = gestorUsuarios.ObtenerUsuarios();

                
                var listaFinal = new List<Usuario>();

                foreach (var u in usuarios)
                {
                    if (u.Rol.Equals("chofer", StringComparison.OrdinalIgnoreCase) ||
                        u.Rol.Equals("ChoferH", StringComparison.OrdinalIgnoreCase))
                    {
                        var chofer = new ChoferH
                        {
                            Identificacion = u.Identificacion,
                            Nombre = u.Nombre,
                            PrimerApellido = u.PrimerApellido,
                            SegundoApellido = u.SegundoApellido,
                            Correo = u.Correo,
                            Telefono = u.Telefono,
                            Direccion = u.Direccion,
                            NombreUsuario = u.NombreUsuario,
                            Contrasenia = u.Contrasenia,
                            Rol = "ChoferH",
                            IdSocio = (u is ChoferH ch) ? ch.IdSocio : "", // si ya venía de un ChoferH
                            IdBusAsignado = (u is ChoferH ch2) ? ch2.IdBusAsignado : ""
                        };

                        listaFinal.Add(chofer);
                    }
                    else
                    {
                        listaFinal.Add(u);
                    }
                }

                return listaFinal;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener usuarios: {ex.Message}");
            }
        }

        public List<Usuario> ObtenerUsuariosPorRol(string rol)
        {
            try
            {
                var todosUsuarios = ObtenerTodosUsuarios();
                return todosUsuarios
                        .Where(u => string.Equals(u.Rol?.Trim(), rol?.Trim(), StringComparison.OrdinalIgnoreCase))
                        .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener usuarios por rol: {ex.Message}");
            }
        }

        public void ActualizarUsuario(Usuario usuario)
        {
            if (usuario == null)
                throw new ArgumentNullException(nameof(usuario));

            ValidarUsuario(usuario);

            try
            {
                if (gestorUsuarios.ExisteNombreUsuario(usuario.NombreUsuario, usuario.Identificacion))
                    throw new Exception("Ya existe otro usuario con ese nombre de usuario");

                gestorUsuarios.ActualizarUsuario(usuario);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar usuario: {ex.Message}");
            }
        }

        public void EliminarUsuario(string identificacion)
        {
            try
            {
                gestorUsuarios.EliminarUsuario(identificacion);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar usuario: {ex.Message}");
            }
        }

        public Usuario BuscarUsuario(string identificacion)
        {
            try
            {
                return gestorUsuarios.BuscarPorIdentificacion(identificacion);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al buscar usuario: {ex.Message}");
            }
        }

        public Usuario Login(string nombreUsuario, string contraseña)
        {
            try
            {
                var usuarios = ObtenerTodosUsuarios();
                return usuarios.FirstOrDefault(u =>
                    u.NombreUsuario == nombreUsuario &&
                    u.Contrasenia == contraseña);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en login: {ex.Message}");
            }
        }

        public ChoferH ObtenerChoferConBus(string identificacion)
        {
            var usuario = BuscarUsuario(identificacion) as ChoferH;
            if (usuario != null && !string.IsNullOrEmpty(usuario.IdBusAsignado))
            {

                return usuario;
            }
            return usuario;
        }

        public List<ChoferH> ObtenerChoferesPorSocio(string idSocio)
        {
            var todosUsuarios = ObtenerTodosUsuarios();
            return todosUsuarios
                .Where(u => u is ChoferH && ((ChoferH)u).IdSocio == idSocio)
                .Cast<ChoferH>()
                .ToList();
        }

        public bool ValidarContrasenia(string contrasenia)
        {
            List<string> errores = new List<string>();

            if (string.IsNullOrWhiteSpace(contrasenia))
                throw new Exception("La contraseña es obligatoria");

            if (contrasenia.Length < 14)
                errores.Add(" Mínimo 14 caracteres");


            if (!contrasenia.Any(char.IsUpper))
                errores.Add("Al menos una letra mayúscula");


            if (!contrasenia.Any(char.IsLower))
                errores.Add("Al menos una letra minúscula");


            if (!contrasenia.Any(char.IsDigit))
                errores.Add(" Al menos un número");


            string caracteresEspeciales = "¡$%&/.*-+#";
            if (!contrasenia.Any(c => caracteresEspeciales.Contains(c)))
                errores.Add(" Al menos un carácter especial: ¡$%&/.*-+#");

            if (errores.Count > 0)
            {
                throw new Exception("La contraseña no cumple con los requisitos:\n\n" +
                                  string.Join("\n", errores));
            }

            return true;
        }
        

        
        public void ValidarUsuario(Usuario usuario) // validaciones para los campos 
        {
            List<string> errores = new List<string>();

            // esta parte es para quitar espacios en blanco
            string identificacion = usuario.Identificacion?.Trim() ?? string.Empty;  
            string telefono = usuario.Telefono?.Trim() ?? string.Empty;
            string nombre = usuario.Nombre?.Trim() ?? string.Empty;
            string primerApellido = usuario.PrimerApellido?.Trim() ?? string.Empty;
            string correo = usuario.Correo?.Trim() ?? string.Empty;
            string direccion = usuario.Direccion?.Trim() ?? string.Empty;
            string nombreUsuario = usuario.NombreUsuario?.Trim() ?? string.Empty;
            string rol = usuario.Rol?.Trim() ?? string.Empty;

           
            //esto es para verificar si es vacia o invalido y guarda errores a la lista errores
            if (string.IsNullOrEmpty(identificacion))
                errores.Add("La identificación es obligatoria");
            else if (identificacion.Length != 9)
                errores.Add("La identificación debe tener exactamente 9 dígitos");
            else if (!EsNumerico(identificacion))//aqui verifica que la cedula sea numerica con la funcion de Esnumerico que esta mas abajo
                errores.Add("La identificación debe contener solo números");

            
            if (string.IsNullOrEmpty(nombre))
                errores.Add("El nombre es obligatorio");
            if (string.IsNullOrEmpty(primerApellido))
                errores.Add("El primer apellido es obligatorio");

  
            if (string.IsNullOrEmpty(correo))
                errores.Add("El correo electrónico es obligatorio");
            else if (!correo.Contains("@") || !correo.Contains("."))
                errores.Add("El correo electrónico no tiene un formato válido");

            
            if (string.IsNullOrEmpty(telefono))
                errores.Add("El teléfono es obligatorio");
            else if (!EsNumerico(telefono))
                errores.Add("El teléfono debe contener solo números");
            else if (telefono.Length < 8)
                errores.Add("El teléfono debe tener al menos 8 dígitos");

            if (string.IsNullOrEmpty(direccion))
                errores.Add("La dirección es obligatoria");
            if (string.IsNullOrEmpty(nombreUsuario))
                errores.Add("El nombre de usuario es obligatorio");
            if (string.IsNullOrEmpty(rol))
                errores.Add("El rol es obligatorio");
            else if (!new[] { "Administrador", "Consultor", "ChoferH", "Chofer" }
                .Contains(rol, StringComparer.OrdinalIgnoreCase))
                errores.Add("El rol no es válido");

            if (errores.Count > 0)
                throw new Exception(string.Join("\n", errores));//si la lista contiene "errores" o !null lanza una ventana con lo que tiene la lista
        }


        private bool EsNumerico(string valor)// metodo para comprobar que sea un numero
        {
            return !string.IsNullOrWhiteSpace(valor) && valor.All(char.IsDigit);
        }





    }
}
