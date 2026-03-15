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

    public class InstitucionDto
    {


        public int idInstitucion { get; set; }
        public required string txtCodigo { get; set; }
        public required string txtNombre { get; set; }
        public required string txtDireccion { get; set; }
        public required decimal Latitud { get; set; }
        public required decimal Longitud { get; set; }

        public DateTime? fcFechaIngreso { get; set; }
        public string? txtUsuarioIngreso { get; set; }
        public DateTime? fcFechaModifica { get; set; }
        public string? txtUsuarioModifica { get; set; }
        public required bool txtestado { get; set; }





    }

    public class InstitucionComboDto
    {
        public int idInstitucion { get; set; }
        public string? txtCodigo { get; set; }
        public string? txtNombre { get; set; }
    }


}
