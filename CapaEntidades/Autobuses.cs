using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CapaEntidades
{
    [Table("Autobuses")]
    public class Autobuses
    {
        [Key]
        public string codigo { get; set; }
        public string placa { get; set; }
        public string Tipo { get; set; }
        public string IdChofer { get; set; }
        public string IdSocio { get; set; }
        
        public virtual Usuario? Chofer { get; set; }
        
        public virtual Socio? Socio { get; set; }

        // Propiedades adicionales para mostrar nombres
        [NotMapped]
        public string NombreChofer { get; set; }
        [NotMapped]
        public string NombreSocio { get; set; }
        
        // Constructores y demás código...
        public Autobuses()
        {
        }
        public Autobuses(string codigo, string placa, string tipo, string idChofer, string idSocio)
        {
            this.codigo = codigo;
            this.placa = placa;
            Tipo = tipo;
            IdChofer = idChofer;
            IdSocio = idSocio;
        }
    }
}
