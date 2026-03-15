using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Domain.Entities
{

    [Table("DetalleCarreras")]
    public class DetalleCarrera
    {
  

        [Key]
        public int idCarreraDetalle { get; set; }
        public  int? idCarrera { get; set; }

        public required string txtNombrePersona { get; set; }
        public required string txtDestino { get; set; }
        public  string? txDescripcion { get; set; }

        public CabeceraCarrera Carrera { get; set; }



    }
}
