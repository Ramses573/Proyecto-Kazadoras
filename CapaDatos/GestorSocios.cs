using CapaEntidades;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace CapaDatos
{
    public class GestorSocios
    {
        private readonly TransporteContext _context;

        public GestorSocios()
        {
            _context = new TransporteContext();
        }

        // guardar socio en la base de datos
        public void GuardarSocios(Socio socio)
        {
            // Verifica si existe un socio con la misma id
            if (_context.Socios.Any(s => s.Identificacion == socio.Identificacion))
            {
                throw new Exception("Ya existe un socio con esta identificacion.");
            }

            _context.Socios.Add(socio);
            _context.SaveChanges();
        }

        // obtener todos los socios
        public List<Socio> ObtenerSocios()
        {
            return _context.Socios.ToList();
        }

        //actualizar un socio
        public void ActualizarSocio(Socio socioActualizado)
        {
            var socioExistente = _context.Socios
                .FirstOrDefault(s => s.Identificacion == socioActualizado.Identificacion);

            if (socioExistente != null)
            {
                // se actualizan los datos 
                socioExistente.Nombre = socioActualizado.Nombre;
                socioExistente.PrimerApellido = socioActualizado.PrimerApellido;
                socioExistente.SegundoApellido = socioActualizado.SegundoApellido;
                socioExistente.Correo = socioActualizado.Correo;
                socioExistente.Telefono = socioActualizado.Telefono;

                _context.SaveChanges();
            }
            else
            {
                throw new Exception("Socio no encontrado para actualizar.");
            }
        }

        //eliminar un socio por id 
        public void EliminarSocio(string identificacion)
        {
            var socio = _context.Socios
                .FirstOrDefault(s => s.Identificacion == identificacion);

            if (socio != null)
            {
                _context.Socios.Remove(socio);
                _context.SaveChanges();
            }
            else
            {
                throw new Exception("Socio no encontrado para eliminar.");
            }
        }

        //buscar socio por id 
        public Socio BuscarId(string identificacion)
        {
            return _context.Socios
                .FirstOrDefault(s => s.Identificacion == identificacion);
        }

        // Método opcional para ver si existe socoo
        public bool ExisteSocio(string identificacion)
        {
            return _context.Socios.Any(s => s.Identificacion == identificacion);
        }

        // Método para contar total de socios
        /* public int ContarSocios()
         {
             return _context.Socios.Count();
         }*/
    }


}
