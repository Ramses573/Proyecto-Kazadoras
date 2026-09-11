using CapaEntidades;
using Microsoft.EntityFrameworkCore;

namespace CapaDatos
{
    public class GestorAutobuses
    {
        private readonly TransporteContext _context;

        public GestorAutobuses()
        {
            _context = new TransporteContext();
        }

        // Se conserva para compatibilidad con el arranque anterior basado en XML.
        public void VerificarOCrearArchivo()
        {
        }

        public void GuardarAutobus(Autobuses nuevo)
        {
            if (_context.Autobuses.Any(a => a.codigo == nuevo.codigo))
                throw new Exception("Ya existe un autobús con ese código.");

            _context.Autobuses.Add(nuevo);
            ActualizarAsignacion(null, nuevo.IdChofer, nuevo.codigo);
            _context.SaveChanges();
        }

        public List<Autobuses> CargarAutobuses()
        {
            var buses = _context.Autobuses.AsNoTracking().ToList();
            var idsChoferes = buses.Select(b => b.IdChofer).Distinct().ToList();
            var idsSocios = buses.Select(b => b.IdSocio).Distinct().ToList();

            var nombresChoferes = _context.Usuarios.AsNoTracking()
                .Where(u => idsChoferes.Contains(u.Identificacion))
                .ToDictionary(u => u.Identificacion, u => u.Nombre);
            var nombresSocios = _context.Socios.AsNoTracking()
                .Where(s => idsSocios.Contains(s.Identificacion))
                .ToDictionary(s => s.Identificacion, s => s.Nombre);

            foreach (var bus in buses)
            {
                bus.NombreChofer = nombresChoferes.TryGetValue(bus.IdChofer, out var nombreChofer)
                    ? nombreChofer
                    : "Desconocido";
                bus.NombreSocio = nombresSocios.TryGetValue(bus.IdSocio, out var nombreSocio)
                    ? nombreSocio
                    : "Desconocido";
            }

            return buses;
        }

        public void ModificarAutobus(Autobuses autobus)
        {
            using var transaction = _context.Database.BeginTransaction();

            var existente = _context.Autobuses.FirstOrDefault(a => a.codigo == autobus.codigo);
            if (existente == null)
                throw new Exception("Autobús no encontrado.");

            if (_context.Autobuses.Any(a => a.placa == autobus.placa && a.codigo != autobus.codigo))
                throw new Exception("La placa ya está asignada a otro autobús.");

            string choferAnterior = existente.IdChofer;
            existente.placa = autobus.placa;
            existente.Tipo = autobus.Tipo;
            existente.IdChofer = autobus.IdChofer;
            existente.IdSocio = autobus.IdSocio;

            ActualizarAsignacion(choferAnterior, autobus.IdChofer, autobus.codigo);
            _context.SaveChanges();
            transaction.Commit();
        }

        public void EliminarAutobus(string codigo)
        {
            using var transaction = _context.Database.BeginTransaction();

            var autobus = _context.Autobuses.FirstOrDefault(a => a.codigo == codigo);
            if (autobus == null)
                throw new Exception("Autobús no encontrado.");

            var usuario = _context.Usuarios.FirstOrDefault(u => u.Identificacion == autobus.IdChofer);
            if (usuario != null && usuario.IdBusAsignado == autobus.codigo)
                usuario.IdBusAsignado = null;

            _context.Autobuses.Remove(autobus);
            _context.SaveChanges();
            transaction.Commit();
        }

        public void SincronizarConUsuario(string idChofer, string codigoBus)
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Identificacion == idChofer);
            if (usuario == null)
                throw new Exception("El chofer no existe.");

            usuario.IdBusAsignado = codigoBus;
            _context.SaveChanges();
        }

        public List<Autobuses> ObtenerPorChofer(string idChofer)
        {
            return CargarAutobuses()
                .Where(a => a.IdChofer == idChofer)
                .ToList();
        }

        public List<Autobuses> ObtenerPorSocio(string idSocio)
        {
            return CargarAutobuses()
                .Where(a => a.IdSocio == idSocio)
                .ToList();
        }

        private void ActualizarAsignacion(string? choferAnterior, string choferNuevo, string codigoBus)
        {
            if (!string.IsNullOrWhiteSpace(choferAnterior) && choferAnterior != choferNuevo)
            {
                var anterior = _context.Usuarios.FirstOrDefault(u => u.Identificacion == choferAnterior);
                if (anterior != null && anterior.IdBusAsignado == codigoBus)
                    anterior.IdBusAsignado = null;
            }

            var nuevo = _context.Usuarios.FirstOrDefault(u => u.Identificacion == choferNuevo);
            if (nuevo == null)
                throw new Exception("El chofer seleccionado no existe.");

            nuevo.IdBusAsignado = codigoBus;
        }
    }
}
