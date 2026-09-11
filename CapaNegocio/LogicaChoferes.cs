using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;

namespace CapaNegocio
{
    public class LogicaChoferes
    {
        private GestorChoferes gestorChoferes;

        public LogicaChoferes()
        {
            gestorChoferes = new GestorChoferes();
        }

       
        public bool ValidarChofer(Chofer chofer)
        {
            List<string> errores = new List<string>();

            // Validar que el ID no esté vacío
            if (string.IsNullOrWhiteSpace(chofer.Id))
            {
                errores.Add("El ID del chofer es obligatorio");
            }
            else
            {
                // Validar que el ID tenga exactamente 9 dígitos
                if (chofer.Id.Length != 9)
                {
                    errores.Add("El ID del chofer debe tener exactamente 9 dígitos");
                }

                // Validar que el ID contenga solo números
                if (!EsNumerico(chofer.Id))
                {
                    errores.Add("El ID del chofer debe contener solo números, sin espacios ni guiones");
                }
            }

            // Validar que el nombre no esté vacío
            if (string.IsNullOrWhiteSpace(chofer.Nombre))
            {
                errores.Add("El nombre del chofer es obligatorio");
            }

            // Si hay errores, lanzar excepción con todos los mensajes
            if (errores.Count > 0)
            {
                throw new Exception("Errores de validación:\n\n" + string.Join("\n", errores));
            }

            return true;
        }

      
        public void RegistrarChofer(Chofer chofer)
        {
            try
            {
                if (ValidarChofer(chofer))
                {
                    // Verificar si ya existe un chofer con ese ID
                    var choferExistente = gestorChoferes.CargarChoferes()
                        .Find(c => c.Id == chofer.Id);

                    if (choferExistente != null)
                    {
                        throw new Exception("Ya existe un chofer con este ID");
                    }

                    gestorChoferes.GuardarChofer(chofer);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al registrar chofer: {ex.Message}");
            }
        }

        
        public List<Chofer> ObtenerTodosChoferes()
        {
            try
            {
                return gestorChoferes.CargarChoferes();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener choferes: {ex.Message}");
            }
        }

      
        public void ActualizarChofer(Chofer chofer)
        {
            try
            {
                if (ValidarChofer(chofer))
                {
                    // Verificar que el chofer existe
                    var choferExistente = gestorChoferes.CargarChoferes()
                        .Find(c => c.Id == chofer.Id);

                    if (choferExistente == null)
                    {
                        throw new Exception("Chofer no encontrado");
                    }

                    gestorChoferes.ModificarChofer(chofer);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar chofer: {ex.Message}");
            }
        }

        
        public void EliminarChofer(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                {
                    throw new Exception("El ID es obligatorio");
                }

                // Verificar que el chofer existe
                var choferExistente = gestorChoferes.CargarChoferes()
                    .Find(c => c.Id == id);

                if (choferExistente == null)
                {
                    throw new Exception("Chofer no encontrado");
                }

                gestorChoferes.EliminarChofer(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar chofer: {ex.Message}");
            }
        }

        
        public Chofer BuscarChofer(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                {
                    throw new Exception("El ID es obligatorio");
                }

                return gestorChoferes.CargarChoferes()
                    .Find(c => c.Id == id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al buscar chofer: {ex.Message}");
            }
        }

        
        public bool ExisteChofer(string id)
        {
            return gestorChoferes.CargarChoferes()
                .Exists(c => c.Id == id);
        }

        
        private bool EsNumerico(string valor)
        {
            return long.TryParse(valor, out _);
        }
    }
}
