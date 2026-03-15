using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Domain.Entities
{

    [Table("Rutas")]
    public class Ruta
    {
  

        [Key]
        public int idRuta { get; set; }


        public required string txtCodigo { get; set; }
        public required string txtDescripcion { get; set; }
        public required int idUsuarioChofer { get; set; }
        public required int idInstitucion { get; set; }

        public bool txtEstado { get; set; }

        public DateTime? fcFechaIngreso { get; set; }
        public string? txtUsuarioIngreso { get; set; }
        public DateTime? fcFechaModifica { get; set; }
        public string? txtUsuarioModifica { get; set; }

        // Relaciones de navegación
        public Usuario? Chofer { get; set; }
        public Institucion? Institucion { get; set; }


        public ICollection<RutaDetalle> Detalles { get; set; } = new List<RutaDetalle>();

    }
}
