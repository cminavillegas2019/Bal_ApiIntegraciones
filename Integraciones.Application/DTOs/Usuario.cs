using Integraciones.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Application.DTOs
{

  
    public class UsuarioDto
    {


        public int idUsuario { get; set; }

        public required string txtUsuario { get; set; }
        public required string txtClave { get; set; }
        public required string txtidentificacion { get; set; }
        public required string txtNombres { get; set; }
        public required string txtApellidos { get; set; }
        public int idTipoRol { get; set; }
        public string? nombreRol { get; set; }
        public string? txtDireccion { get; set; }
        public string? txtTelefono { get; set; }
        public string? txtEmail { get; set; }

        public string? txtUsuarioIngreso { get; set; }
        public DateTime? fcFechaIngreso { get; set; }


        public string? txtUsuarioAprueba { get; set; }
        public DateTime? fcfechaAprobacion { get; set; }

        public string? txtUsuarioModifica { get; set; }
        public DateTime? fcFechaModifica { get; set; }

        public string txtestado { get; set; } = string.Empty;
        public string? txtDescripcionEstado { get; set; } = string.Empty;

   

    }
    public class UsuarioComboDto
    {
        public int idUsuario { get; set; }
        public required string txtNombres { get; set; }
        public required string txtApellidos { get; set; }
    }

    public class EstadoComboDto
    {
        public required string txtEstado { get; set; }
        public required string txtDescripcion { get; set; }
      


    public class RolComboDto
    {
        public int idTipoRol { get; set; }
        public required string txtCodigo { get; set; }
        public required string txtNombre { get; set; }
    }



    }
}
