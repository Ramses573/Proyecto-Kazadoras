using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    [Table("Choferes")]
    public class Chofer
    {
        [Key]
        [StringLength(9)]
        public string Id { get; set; }

        
        public string Nombre { get; set; }

        public Chofer() { }

        public Chofer(string id, string nombre)
        {
            Id = id;
            Nombre = nombre;
        }
    }
}
