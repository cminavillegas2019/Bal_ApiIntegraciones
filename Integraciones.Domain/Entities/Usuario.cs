using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Domain.Entities
{

    [Table("Usuarios")]
    public class Usuario
    {
  

        [Key]
        public int idUsuario { get; set; }

        public required string txtUsuario { get; set; }
        public required string txtClave { get; set; }
        public required string txtidentificacion { get; set; }
        public required string txtNombres { get; set; }
        public required string txtApellidos { get; set; }

        public  string? txtDireccion { get; set; }
        public  string? txtTelefono { get; set; }
        public  string? txtEmail { get; set; }

        public string? txtUsuarioIngreso { get; set; }
        public DateTime? fcFechaIngreso { get; set; }
      

        public string? txtUsuarioAprueba { get; set; }
        public DateTime? fcfechaAprobacion { get; set; }

        public string? txtUsuarioModifica { get; set; }
        public DateTime? fcFechaModifica { get; set; }
       
        public required string txtestado { get; set; }

        public int idTipoRol { get; set; }
        public  TipoRol? TipoRol { get; set; }



        //Propiedad de navegación: todas las carreras que tiene este chofer
        public ICollection<CabeceraCarrera>? Carreras { get; set; } = new List<CabeceraCarrera>();
        public ICollection<Alumno> AlumnosRepresentados { get; set; } = new List<Alumno>();
        public ICollection<Ruta>? Rutas { get; set; } = new List<Ruta>();

    }
}
