using CapaEntidades;
using Microsoft.EntityFrameworkCore;

namespace CapaDatos
{
    public class GestorRevisiones
    {
        private readonly TransporteContext _context;

        public GestorRevisiones()
        {
            _context = new TransporteContext();
        }

        public void GuardarRevision(Revision revision)
        {
            if (revision == null)
                throw new ArgumentNullException(nameof(revision));

            _context.Revisiones.Add(revision);
            _context.SaveChanges();
        }

        public List<Revision> ObtenerPorBus(string codigoBus)
        {
            return _context.Revisiones.AsNoTracking()
                .Where(r => r.CodigoBus == codigoBus)
                .OrderByDescending(r => r.Fecha)
                .ToList();
        }

        public List<Revision> CargarTodas()
        {
            return _context.Revisiones.AsNoTracking()
                .OrderByDescending(r => r.Fecha)
                .ToList();
        }

        public bool EliminarRevision(string codigoBus, DateTime fecha)
        {
            var revision = _context.Revisiones
                .FirstOrDefault(r => r.CodigoBus == codigoBus && r.Fecha == fecha);

            if (revision == null)
            {
                revision = _context.Revisiones
                    .ToList()
                    .FirstOrDefault(r => r.CodigoBus == codigoBus && r.Fecha.Date == fecha.Date);
            }

            if (revision == null)
                return false;

            _context.Revisiones.Remove(revision);
            _context.SaveChanges();
            return true;
        }
    }
}
