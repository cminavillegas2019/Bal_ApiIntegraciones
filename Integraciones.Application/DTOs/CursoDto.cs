using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Domain.Entities
{

  
    public class CursoDto
    {

        public int idCurso { get; set; }

        public required string txtDescripcion { get; set; }
        public DateTime? fcFechaIngreso { get; set; }
        public string? txtUsuarioIngreso { get; set; }
        public DateTime? fcFechaModifica { get; set; }
        public string? txtUsuarioModifica { get; set; }

        public bool txtestado { get; set; }


    }



    public class CursoComboDto
    {
        public int idCurso { get; set; }
        public string? txtDescripcion { get; set; }
      
    }
}
