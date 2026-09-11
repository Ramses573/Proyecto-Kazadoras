using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    [Table("Socios")]
    public class Socio
    {

        [Key]
        public string Identificacion { get; set; }

        
        public string Nombre { get; set; }

        
        public string PrimerApellido { get; set; }

       
        public string SegundoApellido { get; set; }

       
        public string Correo { get; set; }

      
        public string Telefono { get; set; }

        // Navegación
        public virtual ICollection<Usuario> Choferes { get; set; } = new List<Usuario>();

        [NotMapped]
        public string NombreCompleto => $"{Nombre} {PrimerApellido} {SegundoApellido}";
    }

}
