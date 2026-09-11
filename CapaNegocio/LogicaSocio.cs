using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class LogicaSocio
    {
        private GestorSocios gestorSocios;  

      
        public LogicaSocio()    // Constructor
        {
            gestorSocios = new GestorSocios(); 
        }

        public bool ValidarSocio(Socio socio)
        {
            if (socio == null)
                throw new ArgumentNullException(nameof(socio));

            // Validaciones
            if (string.IsNullOrEmpty(socio.Identificacion))
                throw new Exception("La identificación es obligatoria");

            if (socio.Identificacion.Length != 9 || !socio.Identificacion.All(char.IsDigit))
                throw new Exception("La identificación debe tener exactamente 9 dígitos");

            if (string.IsNullOrEmpty(socio.Nombre))
                throw new Exception("El nombre es obligatorio");

            if (string.IsNullOrEmpty(socio.PrimerApellido))
                throw new Exception("El primer apellido es obligatorio");

            // Validar formato dl correo
            if (string.IsNullOrWhiteSpace(socio.Correo) ||
                !socio.Correo.Contains("@") || !socio.Correo.Contains("."))
                throw new Exception("El correo electrónico no tiene formato válido");

            // Validar que telefono tenga 8 digitos 
            if (socio.Telefono == null || socio.Telefono.Length != 8 || !socio.Telefono.All(char.IsDigit))
                throw new Exception("El teléfono debe tener exactamente 8 dígitos");

            return true;
        }

        public void RegistrarSocio(Socio socio)
        {
            try
            {
                if (ValidarSocio(socio))
                {
                    // Verificar si ya existe
                    var socioExistente = gestorSocios.BuscarId(socio.Identificacion);  
                    if (socioExistente != null)
                    {
                        throw new Exception("Ya existe un socio con esta identificación");
                    }

                    gestorSocios.GuardarSocios(socio);  
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al registrar socio: {ex.Message}");
            }
        }

        public List<Socio> ObtenerTodosSocios()
        {
            try
            {
                return gestorSocios.ObtenerSocios();  //esto usa el metodo en GestorSocios de leer y convertir obketos socios a lista
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener socios: {ex.Message}");
            }
        }

        public void ActualizarSocio(Socio socio)
        {
            try
            {
                if (ValidarSocio(socio))
                {
                    // Verificar que el socio existe antes de actualizar
                    var socioExistente = gestorSocios.BuscarId(socio.Identificacion);  
                    if (socioExistente == null)
                    {
                        throw new Exception("Socio no encontrado");
                    }

                    gestorSocios.ActualizarSocio(socio);  
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar socio: {ex.Message}");
            }
        }

        public void EliminarSocio(string identificacion)
        {
            try
            {
                if (string.IsNullOrEmpty(identificacion))
                    throw new Exception("La identificación es obligatoria");

                // Verifica que exista antes de eliminar
                var socioExistente = gestorSocios.BuscarId(identificacion);  
                if (socioExistente == null)
                {
                    throw new Exception("No se puede eliminar, Socio no encontrado");
                }

                gestorSocios.EliminarSocio(identificacion);  
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar socio: {ex.Message}");
            }
        }

        public Socio BuscarSocio(string identificacion)
        {
            try
            {
                if (string.IsNullOrEmpty(identificacion))
                    throw new Exception("La identificación es obligatoria");

                return gestorSocios.BuscarId(identificacion);  
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al buscar socio: {ex.Message}");
            }
        }

        public bool ExisteSocio(string identificacion)
        {
            return gestorSocios.BuscarId(identificacion) != null;  
        }
    }
}
