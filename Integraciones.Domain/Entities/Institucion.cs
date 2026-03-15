using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Domain.Entities
{

    [Table("Instituciones")]
    public class Institucion
    {
  

        [Key]
        public int idInstitucion { get; set; }

        public required string txtCodigo { get; set; }
        public required string txtNombre { get; set; }
        public required string txtDireccion { get; set; }
        public required decimal Latitud { get; set; }
        public required decimal Longitud { get; set; }

        public DateTime? fcFechaIngreso { get; set; }
        public string? txtUsuarioIngreso { get; set; }
        public DateTime? fcFechaModifica { get; set; }
        public string? txtUsuarioModifica { get; set; }

        public required bool txtestado { get; set; }

        public ICollection<CabeceraCarrera>? Carreras { get; set; } = new List<CabeceraCarrera>();
        public ICollection<Alumno> Alumnos { get; set; } = new List<Alumno>();
        public ICollection<Ruta>? Rutas { get; set; } = new List<Ruta>();


    }
}
