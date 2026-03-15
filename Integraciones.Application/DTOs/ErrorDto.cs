using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Application.DTOs
{
    public class ErrorDto
    {
        public int Codigo { get; set; }
        public string Mensaje { get; set; }
    }

    public class ServiceResult
    {
        public bool Success { get; set; }      // indica si salió bien
        public string Message { get; set; } = ""; // el mensaje (éxito o error)
    }
}
