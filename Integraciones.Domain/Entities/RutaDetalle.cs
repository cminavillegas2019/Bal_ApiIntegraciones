using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Domain.Entities
{

    [Table("RutaDetalle")]
    public class RutaDetalle
    {
  

        [Key]
        public int idDetalleRuta { get; set; }
        public  int? idRuta { get; set; }
        public int? idAlumno { get; set; }
        public Ruta ruta { get; set; }

        // 🔹 Nueva propiedad de navegación a Alumno
        public Alumno Alumno { get; set; }


    }
}
