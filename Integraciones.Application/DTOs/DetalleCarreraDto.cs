using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Domain.Entities
{

    public class DetalleCarreraDto
    {
  

        [Key]
        public int idCarreraDetalle { get; set; }

        public int? idCarrera { get; set; }
        public  string? txtNombrePersona { get; set; }
        public string? txtDestino { get; set; }
        public  string? txDescripcion { get; set; }



    }
}
