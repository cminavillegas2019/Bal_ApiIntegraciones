using Integraciones.Application.DTOs;
using Integraciones.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Application.Interfaces
{
    public interface IAlumnosSevice
    {

        Task<AlumnoDto?> ObtenerPorId(int id);
        Task<List<AlumnoRutaSelectDto>> ObtenerPorInstitucion(int id);
        Task<ServiceResult> Crear(AlumnoDto dto, IFormFile? FotoArchivo);
        Task<bool> Editar(int id, AlumnoDto dto, IFormFile? FotoArchivo);
        Task<PagedResult<AlumnoDto>> GetAllPagedAsync(int page, int pageSize);
        Task<bool> Eliminar(int id);



    }
}
