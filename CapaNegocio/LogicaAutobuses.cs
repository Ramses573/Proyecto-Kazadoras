using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace CapaNegocio
{
    public class LogicaAutobuses
    {
        private GestorAutobuses gestorAutobuses;
        private GestorChoferes gestorChoferes;
        private GestorSocios gestorSocios;

        public LogicaAutobuses()
        {
            gestorAutobuses = new GestorAutobuses();
            gestorChoferes = new GestorChoferes();
            gestorSocios = new GestorSocios();
        }
        public bool ValidarAutobus(Autobuses autobus)
        {
            if (autobus == null)
                throw new ArgumentNullException(nameof(autobus));

            List<string> errores = new List<string>();

            // Validar código del autobús
            if (string.IsNullOrWhiteSpace(autobus.codigo))
            {
                errores.Add("El código del autobús es obligatorio");
            }
            else if (autobus.codigo.Length < 3)
            {
                errores.Add("El código del autobús debe tener al menos 3 caracteres");
            }

            // Validar placa
            if (string.IsNullOrWhiteSpace(autobus.placa))
            {
                errores.Add("La placa del autobús es obligatoria");
            }
            else if (!ValidarFormatoPlaca(autobus.placa))
            {
                errores.Add("La placa debe tener un formato válido (ejemplo: ABC-123, ABC123 o ABC-1234)");
            }

            // Validar tipo
            if (string.IsNullOrWhiteSpace(autobus.Tipo))
            {
                errores.Add("El tipo de autobús es obligatorio");
            }
            else
            {
                string[] tiposValidos = { "Microbus", "Buseta", "Coaster" };
                if (!tiposValidos.Contains(autobus.Tipo, StringComparer.OrdinalIgnoreCase))
                {
                    errores.Add("El tipo debe ser: Microbus, Buseta o Coaster");
                }
            }

            // Validar que el chofer existe
            if (string.IsNullOrWhiteSpace(autobus.IdChofer))
            {
                errores.Add("Debe asignar un chofer al autobús");
            }
            else
            {
                var choferes = gestorChoferes.CargarChoferes();
                if (!choferes.Any(c => c.Id == autobus.IdChofer))
                {
                    errores.Add($"El chofer con ID '{autobus.IdChofer}' no existe");
                }
            }

            // Validar que el socio existe
            if (string.IsNullOrWhiteSpace(autobus.IdSocio))
            {
                errores.Add("Debe asignar un socio propietario al autobús");
            }
            else
            {
                var socios = gestorSocios.ObtenerSocios();
                if (!socios.Any(s => s.Identificacion == autobus.IdSocio))
                {
                    errores.Add($"El socio con ID '{autobus.IdSocio}' no existe");
                }
            }

            // Si hay errores, lanzar excepción
            if (errores.Count > 0)
            {
                throw new Exception("Errores de validación:\n\n" + string.Join("\n", errores));
            }

            return true;
        }

        
        private bool ValidarFormatoPlaca(string placa)
        {
            // Eliminar espacios y convertir a mayúsculas
            placa = placa.Trim().ToUpper();

            // Patrones válidos: ABC-123, ABC123, ABC-1234
            string patron1 = @"^[A-Z]{3}-?\d{3,4}$"; // ABC-123 o ABC123 o ABC-1234
            
            return Regex.IsMatch(placa, patron1);
        }

        
        public void RegistrarAutobus(Autobuses autobus)
        {
            try
            {
                if (ValidarAutobus(autobus))
                {
                    // Verificar que no exista un autobús con el mismo código
                    var autobusExistente = gestorAutobuses.CargarAutobuses()
                        .Find(a => a.codigo.Equals(autobus.codigo, StringComparison.OrdinalIgnoreCase));

                    if (autobusExistente != null)
                    {
                        throw new Exception($"Ya existe un autobús con el código '{autobus.codigo}'");
                    }

                    // Verificar que no exista un autobús con la misma placa
                    var placaExistente = gestorAutobuses.CargarAutobuses()
                        .Find(a => a.placa.Equals(autobus.placa, StringComparison.OrdinalIgnoreCase));

                    if (placaExistente != null)
                    {
                        throw new Exception($"Ya existe un autobús con la placa '{autobus.placa}'");
                    }

                    gestorAutobuses.GuardarAutobus(autobus);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al registrar autobús: {ex.Message}");
            }
        }

      
        public List<Autobuses> ObtenerTodosAutobuses()
        {
            try
            {
                return gestorAutobuses.CargarAutobuses();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener autobuses: {ex.Message}");
            }
        }

      
        public void ActualizarAutobus(Autobuses autobus)
        {
            try
            {
                if (ValidarAutobus(autobus))
                {
                    // Verificar que el autobús existe
                    var autobusExistente = gestorAutobuses.CargarAutobuses()
                        .Find(a => a.codigo.Equals(autobus.codigo, StringComparison.OrdinalIgnoreCase));

                    if (autobusExistente == null)
                    {
                        throw new Exception("Autobús no encontrado");
                    }

                    // Verificar que la nueva placa no esté en uso por otro autobús
                    var placaExistente = gestorAutobuses.CargarAutobuses()
                        .Find(a => a.placa.Equals(autobus.placa, StringComparison.OrdinalIgnoreCase) 
                                && !a.codigo.Equals(autobus.codigo, StringComparison.OrdinalIgnoreCase));

                    if (placaExistente != null)
                    {
                        throw new Exception($"La placa '{autobus.placa}' ya está en uso por otro autobús");
                    }

                    gestorAutobuses.ModificarAutobus(autobus);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar autobús: {ex.Message}");
            }
        }

        
        public void EliminarAutobus(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                {
                    throw new Exception("El código es obligatorio");
                }

                // Verificar que el autobús existe
                var autobusExistente = gestorAutobuses.CargarAutobuses()
                    .Find(a => a.codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase));

                if (autobusExistente == null)
                {
                    throw new Exception("Autobús no encontrado");
                }

                gestorAutobuses.EliminarAutobus(codigo);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar autobús: {ex.Message}");
            }
        }

        
        public Autobuses BuscarAutobus(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                {
                    throw new Exception("El código es obligatorio");
                }

                return gestorAutobuses.CargarAutobuses()
                    .Find(a => a.codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al buscar autobús: {ex.Message}");
            }
        }

        
        public List<Autobuses> ObtenerAutobusesPorChofer(string idChofer)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(idChofer))
                {
                    throw new Exception("El ID del chofer es obligatorio");
                }

                return gestorAutobuses.ObtenerPorChofer(idChofer);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener autobuses por chofer: {ex.Message}");
            }
        }

       
        public List<Autobuses> ObtenerAutobusesPorSocio(string idSocio)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(idSocio))
                {
                    throw new Exception("El ID del socio es obligatorio");
                }

                return gestorAutobuses.ObtenerPorSocio(idSocio);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener autobuses por socio: {ex.Message}");
            }
        }

        
        public bool ExisteAutobus(string codigo)
        {
            return gestorAutobuses.CargarAutobuses()
                .Exists(a => a.codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase));
        }
    }
}
