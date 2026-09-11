
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CapaEntidades
{
    [Table("Revisiones")]
    public class Revision
    {
        [Key]
        public int Id { get; set; }

       
        public string CodigoBus { get; set; }

       
        public DateTime Fecha { get; set; }

        
        public string Tipo { get; set; }

       
        public string Resultado { get; set; }


        // Navegación
        [ForeignKey("CodigoBus")]
        public virtual Autobuses Autobus { get; set; }
    }
}

