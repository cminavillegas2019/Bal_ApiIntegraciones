using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Domain.Entities
{

    [Table("EstadosUsuarios")]
    public class EstadosUsuarios
    {
  

        [Key]
        public int idEstado { get; set; }


        [Required]
        public required string txtCodigo { get; set; }


        [Required]
        public required string txtDescripcion { get; set; }

   


    }
}
