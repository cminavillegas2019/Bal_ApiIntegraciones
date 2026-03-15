using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Domain.Entities
{

    public class CabeceraCarreraDto
    {
  

    
        public int idCarrera { get; set; }

        public required int idUsuarioChofer { get; set; }
        public string NombreChofer { get; set; } = string.Empty;

        public required DateTime fcFecha { get; set; }
        public required string txtHora { get; set; }
        public required int idInstitucion { get; set; }
        public string NombreInstitucion { get; set; } = string.Empty;


        public DateTime? fcFechaIngreso { get; set; }
        public string? txtUsuarioIngreso { get; set; }
        public DateTime? fcFechaModifica { get; set; }
        public string? txtUsuarioModifica { get; set; }

        public  bool txtestado { get; set; }

        public ICollection<DetalleCarreraDto> Detalles { get; set; } = new List<DetalleCarreraDto>();

    }
}
