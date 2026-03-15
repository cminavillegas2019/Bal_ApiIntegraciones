using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Domain.Entities
{

    public class AlumnoDto
    {


        public int idAlumno { get; set; }
        public string? txtIdentificacion { get; set; }
        public required string txtNombre { get; set; }
        public required string txtApellidos { get; set; }

        public required int idInstitucion { get; set; }
        public string NombreInstitucion { get; set; } = string.Empty;

        public required int idRepresentante { get; set; }
        public string NombreRepresentante { get; set; } = string.Empty;

        public required int idCurso { get; set; }
        public string DescripcionCurso { get; set; } = string.Empty;

        public required int idParalelo { get; set; }
        public string DescripcionParalelo { get; set; } = string.Empty;

        public string txtDireccion { get; set; } = string.Empty;
        public  decimal Latitud { get; set; }
        public  decimal Longitud { get; set; }
        public string txtFoto { get; set; } = string.Empty;
        public bool txtEstado { get; set; }


        public DateTime? fcFechaIngreso { get; set; }
        public string? txtUsuarioIngreso { get; set; }
        public DateTime? fcFechaModifica { get; set; }
        public string? txtUsuarioModifica { get; set; }

    
    }


    public class AlumnoRutaSelectDto
    {
        public int IdAlumno { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
    }
}
