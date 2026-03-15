using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Domain.Entities
{

    [Table("Paralelos")]
    public class Paralelo
    {
  

        [Key]
        public int idParalelo { get; set; }

        public required string txtDescripcion { get; set; }
        public DateTime? fcFechaIngreso { get; set; }
        public string? txtUsuarioIngreso { get; set; }
        public DateTime? fcFechaModifica { get; set; }
        public string? txtUsuarioModifica { get; set; }

        public required bool txtestado { get; set; }

        public ICollection<Alumno> Alumnos { get; set; } = new List<Alumno>();

    }
}
