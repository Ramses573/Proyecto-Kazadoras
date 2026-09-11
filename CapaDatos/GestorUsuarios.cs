using CapaEntidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace CapaDatos
{
    public class GestorUsuarios
    {
        private readonly TransporteContext _context;

        public GestorUsuarios()
        {
            _context = new TransporteContext();
        }

        //para guardar en base de datos tabla usuario
        public void GuardarUsuario(Usuario usuario)
        {
            var existente = _context.Usuarios
        .AsNoTracking()
        .FirstOrDefault(u => u.Identificacion == usuario.Identificacion);

            if (existente != null)
                throw new Exception("Ya existe un usuario con esta identificacion.");

            _context.Usuarios.Add(usuario);

            // si es chofer lo guarda en tabla de chofer 
            if (usuario.Rol == "ChoferH")
            {
                _context.Choferes.Add(new Chofer
                {
                    Id = usuario.Identificacion,
                    Nombre = usuario.Nombre
                });
            }

            _context.SaveChanges();
        }

        public bool ExisteNombreUsuario(string nombreUsuario, string? identificacionIgnorada = null)
        {
            return _context.Usuarios.Any(u => u.NombreUsuario == nombreUsuario &&
                (identificacionIgnorada == null || u.Identificacion != identificacionIgnorada));
        }


        public List<Usuario> ObtenerUsuarios()
        {
            var data = _context.Usuarios.ToList();
            List<Usuario> lista = new List<Usuario>();

            foreach (var u in data)
            {
                if (u.Rol.Equals("ChoferH", StringComparison.OrdinalIgnoreCase))
                {
                    lista.Add(new ChoferH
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
                        Rol = u.Rol,
                        IdSocio = u.IdSocio,
                        IdBusAsignado = u.IdBusAsignado
                    });
                }
                else
                {
                    lista.Add(new Usuario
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
                        Rol = u.Rol
                    });
                }
            }

            return lista;
        }

        // actualizar
        public void ActualizarUsuario(Usuario usuario)
        {
            var existente = _context.Usuarios
                .FirstOrDefault(u => u.Identificacion == usuario.Identificacion);

            if (existente == null)
                throw new Exception("Usuario no encontrado para actualizar.");

            // Actualizar datos
            existente.Nombre = usuario.Nombre;
            existente.PrimerApellido = usuario.PrimerApellido;
            existente.SegundoApellido = usuario.SegundoApellido;
            existente.Correo = usuario.Correo;
            existente.Telefono = usuario.Telefono;
            existente.Direccion = usuario.Direccion;
            existente.NombreUsuario = usuario.NombreUsuario;
            existente.Contrasenia = usuario.Contrasenia;
            existente.Rol = usuario.Rol;

            // Si es Chofer se sincroniza tabla Choferes
            if (usuario is ChoferH chofer)
            {
                existente.IdSocio = chofer.IdSocio;
                existente.IdBusAsignado = chofer.IdBusAsignado;


                var choferDB = _context.Choferes
                    .FirstOrDefault(c => c.Id == usuario.Identificacion);

                if (choferDB != null)
                {

                    choferDB.Nombre = usuario.Nombre;
                }
                else
                {

                    _context.Choferes.Add(new Chofer
                    {
                        Id = usuario.Identificacion,
                        Nombre = usuario.Nombre
                    });
                }
            }
            else
            {

                var choferDB = _context.Choferes
                    .FirstOrDefault(c => c.Id == usuario.Identificacion);

                if (choferDB != null)
                    _context.Choferes.Remove(choferDB);

                existente.IdSocio = null;
                existente.IdBusAsignado = null;
            }

            _context.SaveChanges();
        }


        private TransporteContext CrearContexto()
        {
            return new TransporteContext();
        }
        // borrar
        public void EliminarUsuario(string Identificacion)
        {
            var usuario = _context.Usuarios
         .FirstOrDefault(u => u.Identificacion == Identificacion);

            if (usuario == null)
                throw new Exception("Usuario no encontrado para eliminar.");

            
            var choferDB = _context.Choferes
                .FirstOrDefault(c => c.Id == Identificacion);

            if (choferDB != null)
                _context.Choferes.Remove(choferDB);

            _context.Usuarios.Remove(usuario);

            _context.SaveChanges();
        }
        

        // buscar por id
        public Usuario BuscarPorIdentificacion(string Identificacion)
        {
            var u = _context.Usuarios
                .AsNoTracking()
                .FirstOrDefault(u => u.Identificacion == Identificacion);

            if (u == null)
                return null;

            if (u.Rol.Equals("ChoferH", StringComparison.OrdinalIgnoreCase))
            {
                return new ChoferH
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
                    Rol = u.Rol,
                    IdSocio = u.IdSocio,
                    IdBusAsignado = u.IdBusAsignado
                };
            }

            return new Usuario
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
                Rol = u.Rol
            };
        }
    }
}
