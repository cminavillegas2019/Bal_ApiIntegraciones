using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Domain.Entities
{

    public class RutaDetalleDto
    {
  

        [Key]
        public int idDetalleRuta { get; set; }

        public int? idRuta { get; set; }
        public int? idAlumno { get; set; }
        public string? NombreAlumno { get; set; }
        


    }
}
