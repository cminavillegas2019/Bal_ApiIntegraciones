using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Application.DTOs
{

  
    public class ProductoDto
    {

        public int idProducto { get; set; }
        public required int idAseguradora { get; set; }
        public  string? txtAseguradora { get; set; }
        public required int idRamo { get; set; }
        public  string? txtRamo { get; set; }
        public required string txtNombre { get; set; }
        public required decimal vaValorAsegurado { get; set; }
        public DateTime? fcFechaIngreso { get; set; }
        public string? txtUsuarioIngreso { get; set; }
        public DateTime? fcFechaModifica { get; set; }
        public string? txtUsuarioModifica { get; set; }
        public required bool txtestado { get; set; }



    }

}
