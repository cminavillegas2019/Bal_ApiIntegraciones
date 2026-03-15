using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Domain.Entities
{

    public class RutaDto
    {
  

    
        public int idRuta { get; set; }
        public required string txtCodigo { get; set; }
        public required string txtDescripcion { get; set; }

        public required int idUsuarioChofer { get; set; }
        public string NombreChofer { get; set; } = string.Empty;

        public required int idInstitucion { get; set; }
        public string NombreInstitucion { get; set; } = string.Empty;


        public DateTime? fcFechaIngreso { get; set; }
        public string? txtUsuarioIngreso { get; set; }
        public DateTime? fcFechaModifica { get; set; }
        public string? txtUsuarioModifica { get; set; }

        public  bool txtEstado { get; set; }

        public ICollection<RutaDetalleDto> Detalles { get; set; } = new List<RutaDetalleDto>();

     

    }
}
