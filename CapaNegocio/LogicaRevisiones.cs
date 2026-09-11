using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CapaNegocio
{
    public class LogicaRevisiones
    {
        private GestorRevisiones gestorRevisiones;
        private GestorAutobuses gestorAutobuses;

        public LogicaRevisiones()
        {
            gestorRevisiones = new GestorRevisiones();
            gestorAutobuses = new GestorAutobuses();
        }
        public bool ValidarRevision(Revision revision)
        {
            if (revision == null)
                throw new ArgumentNullException(nameof(revision));

            List<string> errores = new List<string>();

            // Validar código del autobús
            if (string.IsNullOrWhiteSpace(revision.CodigoBus))
            {
                errores.Add("El código del autobús es obligatorio");
            }
            else
            {
                // Verificar que el autobús existe
                var autobuses = gestorAutobuses.CargarAutobuses();
                if (!autobuses.Any(a => a.codigo.Equals(revision.CodigoBus, StringComparison.OrdinalIgnoreCase)))
                {
                    errores.Add($"No existe un autobús con el código '{revision.CodigoBus}'");
                }
            }

            // Validar fecha
            if (revision.Fecha == DateTime.MinValue)
            {
                errores.Add("La fecha de revisión es obligatoria");
            }
            else if (revision.Fecha > DateTime.Today)
            {
                errores.Add("La fecha de revisión no puede ser futura");
            }
            else if (revision.Fecha < DateTime.Today.AddYears(-5))
            {
                errores.Add("La fecha de revisión no puede ser mayor a 5 años atrás");
            }

            // Validar tipo de revisión
            if (string.IsNullOrWhiteSpace(revision.Tipo))
            {
                errores.Add("El tipo de revisión es obligatorio");
            }
            else
            {
                string[] tiposValidos = { "Mecanica", "Tecnica", "General" };
                if (!tiposValidos.Contains(revision.Tipo, StringComparer.OrdinalIgnoreCase))
                {
                    errores.Add("El tipo debe ser: Mecanica, Tecnica o General");
                }
            }

            // Validar resultado
            if (string.IsNullOrWhiteSpace(revision.Resultado))
            {
                errores.Add("El resultado de la revisión es obligatorio");
            }
            else
            {
                string[] resultadosValidos = { "Aprobada", "Rechazada", "Pendiente" };
                if (!resultadosValidos.Contains(revision.Resultado, StringComparer.OrdinalIgnoreCase))
                {
                    errores.Add("El resultado debe ser: Aprobada, Rechazada o Pendiente");
                }
            }

            // Si hay errores, lanzar excepción
            if (errores.Count > 0)
            {
                throw new Exception("Errores de validación:\n\n" + string.Join("\n", errores));
            }

            return true;
        }

        
        public void RegistrarRevision(Revision revision)
        {
            try
            {
                if (ValidarRevision(revision))
                {
                    // Verificar si ya existe una revisión para el mismo bus en la misma fecha
                    var revisionesExistentes = gestorRevisiones.ObtenerPorBus(revision.CodigoBus);
                    var revisionDuplicada = revisionesExistentes.FirstOrDefault(r =>
                        r.Fecha.Date == revision.Fecha.Date);

                    if (revisionDuplicada != null)
                    {
                        throw new Exception($"Ya existe una revisión registrada para el bus '{revision.CodigoBus}' en la fecha {revision.Fecha:dd/MM/yyyy}");
                    }

                    gestorRevisiones.GuardarRevision(revision);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al registrar revisión: {ex.Message}");
            }
        }

       
        public List<Revision> ObtenerTodasRevisiones()
        {
            try
            {
                return gestorRevisiones.CargarTodas();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener revisiones: {ex.Message}");
            }
        }

        
        public List<Revision> ObtenerRevisionesPorBus(string codigoBus)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigoBus))
                {
                    throw new Exception("El código del autobús es obligatorio");
                }

                return gestorRevisiones.ObtenerPorBus(codigoBus);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener revisiones por bus: {ex.Message}");
            }
        }

      
        public List<Revision> ObtenerRevisionesPorRangoFechas(DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                if (fechaInicio > fechaFin)
                {
                    throw new Exception("La fecha de inicio no puede ser mayor que la fecha fin");
                }

                var todasRevisiones = gestorRevisiones.CargarTodas();
                return todasRevisiones
                    .Where(r => r.Fecha.Date >= fechaInicio.Date && r.Fecha.Date <= fechaFin.Date)
                    .OrderBy(r => r.Fecha)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener revisiones por rango de fechas: {ex.Message}");
            }
        }

      
        public List<Revision> ObtenerRevisionesPorTipo(string tipo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tipo))
                {
                    throw new Exception("El tipo de revisión es obligatorio");
                }

                var todasRevisiones = gestorRevisiones.CargarTodas();
                return todasRevisiones
                    .Where(r => r.Tipo.Equals(tipo, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener revisiones por tipo: {ex.Message}");
            }
        }

        
        public List<Revision> ObtenerRevisionesPorResultado(string resultado)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(resultado))
                {
                    throw new Exception("El resultado es obligatorio");
                }

                var todasRevisiones = gestorRevisiones.CargarTodas();
                return todasRevisiones
                    .Where(r => r.Resultado.Equals(resultado, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener revisiones por resultado: {ex.Message}");
            }
        }

      
        public void EliminarRevision(string codigoBus, DateTime fecha)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigoBus))
                {
                    throw new Exception("El código del autobús es obligatorio");
                }

                if (fecha == DateTime.MinValue)
                {
                    throw new Exception("La fecha es obligatoria");
                }

                bool eliminado = gestorRevisiones.EliminarRevision(codigoBus, fecha);

                if (!eliminado)
                {
                    throw new Exception($"No se encontró una revisión para el bus '{codigoBus}' en la fecha {fecha:dd/MM/yyyy}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar revisión: {ex.Message}");
            }
        }

        
        public bool TieneRevisionesPendientes(string codigoBus)
        {
            try
            {
                var revisiones = gestorRevisiones.ObtenerPorBus(codigoBus);
                return revisiones.Any(r => r.Resultado.Equals("Pendiente", StringComparison.OrdinalIgnoreCase));
            }
            catch
            {
                return false;
            }
        }

        
        public Revision ObtenerUltimaRevision(string codigoBus)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigoBus))
                {
                    throw new Exception("El código del autobús es obligatorio");
                }

                var revisiones = gestorRevisiones.ObtenerPorBus(codigoBus);
                return revisiones.OrderByDescending(r => r.Fecha).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener última revisión: {ex.Message}");
            }
        }
    }
}
