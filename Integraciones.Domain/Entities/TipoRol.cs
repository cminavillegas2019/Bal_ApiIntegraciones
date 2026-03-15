using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Domain.Entities
{

    [Table("TipoRol")]
    public class TipoRol
    {
  

        [Key]
        public int idTipoRol { get; set; }


        [Required]
        public required string txtCodigo { get; set; }

        [Required]
        public required string txtNombre { get; set; }

   
        // Relación inversa: Usuarios que tienen este rol
        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();

    }
}
