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
    public class GestorChoferes
    {
        
        
            private readonly TransporteContext _context;

            public GestorChoferes()
            {
                _context = new TransporteContext();
            }

            
            public List<Chofer> CargarChoferes()
            {
                return _context.Choferes.AsNoTracking().ToList();
            }

           
            public void GuardarChofer(Chofer nuevo)
            {
                using var trans = _context.Database.BeginTransaction();

                try
                {
                    // Guardar en tabla Choferes
                    _context.Choferes.Add(nuevo);

                    // 2) al crear un chofer se crea un usuario con datos temporales
                    Usuario provisional = new Usuario
                    {
                        Identificacion = nuevo.Id,
                        Nombre = nuevo.Nombre,
                        PrimerApellido = "",
                        SegundoApellido = "",
                        Correo = "",
                        Telefono = "",
                        Direccion = "",
                        NombreUsuario = nuevo.Id,
                        Contrasenia = "temp123",
                        Rol = "ChoferH",
                        IdSocio = null,
                        IdBusAsignado = null
                    };

                    _context.Usuarios.Add(provisional);

                    _context.SaveChanges();
                    trans.Commit();
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }

            public void GuardarSoloChofer(Chofer nuevo)
            {
                if (_context.Choferes.Any(c => c.Id == nuevo.Id))
                    return;

                _context.Choferes.Add(nuevo);
                _context.SaveChanges();
            }

            //modificar
            public void ModificarChofer(Chofer chofer)
            {
                using var trans = _context.Database.BeginTransaction();

                try
                {
                    // actualizar chofer
                    var existente = _context.Choferes.FirstOrDefault(c => c.Id == chofer.Id);
                    if (existente == null)
                        throw new Exception("Chofer no encontrado");

                    existente.Nombre = chofer.Nombre;

                    // 2) actualizar usuario provisional
                    var usuario = _context.Usuarios.FirstOrDefault(u => u.Identificacion == chofer.Id);
                    if (usuario != null)
                    {
                        usuario.Nombre = chofer.Nombre;
                    }

                    _context.SaveChanges();
                    trans.Commit();
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }

            public void EliminarChofer(string id)
            {
                using var trans = _context.Database.BeginTransaction();

                try
                {
                    // borrar Chofer
                    var chofer = _context.Choferes.FirstOrDefault(c => c.Id == id);
                    if (chofer != null)
                        _context.Choferes.Remove(chofer);

                    // 2) borrar su Usuario asociado
                    var usuario = _context.Usuarios.FirstOrDefault(u => u.Identificacion == id);
                    if (usuario != null)
                        _context.Usuarios.Remove(usuario);

                    _context.SaveChanges();
                    trans.Commit();
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }
    }


