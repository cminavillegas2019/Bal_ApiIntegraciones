using Integraciones.Application.DTOs;
using Integraciones.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Application.Interfaces
{
    public interface IRutaSevice

    {
        Task<List<RutaDto>> ObtenerTodas();
        Task<RutaDto?> ObtenerPorId(int id);
        Task<ServiceResult> Crear(RutaDto dto);
        Task<bool> Editar(int id, RutaDto dto);
        Task<PagedResult<RutaDto>> GetAllPagedAsync(int page, int pageSize);
        Task<bool> Eliminar(int id);



    }   
}
