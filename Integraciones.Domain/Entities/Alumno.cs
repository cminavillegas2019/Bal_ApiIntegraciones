using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Domain.Entities
{
    [Table("Alumnos")]
    public class Alumno
    {
        [Key]
        public int idAlumno { get; set; }

        public  string? txtIdentificacion { get; set; }
        public required string txtNombre { get; set; }
        public required string txtApellidos { get; set; }

        // Claves foráneas
        public required int idInstitucion { get; set; }
        public required int idRepresentante { get; set; }
        public required int idCurso { get; set; }
        public required int idParalelo { get; set; }

        public required string txtDireccion { get; set; }
        public required decimal Latitud { get; set; }
        public required decimal Longitud { get; set; }
        public  string? txtFoto { get; set; }
        public bool txtEstado { get; set; }

        public DateTime? fcFechaIngreso { get; set; }
        public string? txtUsuarioIngreso { get; set; }
        public DateTime? fcFechaModifica { get; set; }
        public string? txtUsuarioModifica { get; set; }

        // Relaciones de navegación
        public Usuario? Representante { get; set; }     // EF infiere FK idRepresentante
        public Institucion? Institucion { get; set; }  // EF infiere FK idInstitucion
        public Curso? Curso { get; set; }              // EF infiere FK idCurso
        public Paralelo? Paralelo { get; set; }        // EF infiere FK idParalelo
    }

}
