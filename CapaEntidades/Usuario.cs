using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidades
{
    [Table("Usuarios")]
    public class Usuario
    {
        [Key]
        public string Identificacion { get; set; }

       
        public string Nombre { get; set; }

        
        public string PrimerApellido { get; set; }

        
        public string SegundoApellido { get; set; }

       
        public string Correo { get; set; }

        
        public string Telefono { get; set; }

       
        public string Direccion { get; set; }

       
        public string NombreUsuario { get; set; }

        
        public string Contrasenia { get; set; }

        
        public string Rol { get; set; }

        // Para manejar la herencia con ChoferH
        
        public string? IdSocio { get; set; }

       
        public string? IdBusAsignado { get; set; }


        // Navegación
        [ForeignKey("IdSocio")]
        public virtual Socio? Socio { get; set; }


    }

    public class ChoferH : Usuario
    {
        public ChoferH()
        {
            Rol = "chofer";
        }

    }
}
