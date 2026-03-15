using Integraciones.Application.DTOs;
using Integraciones.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Application.Interfaces
{
    public interface ICarreraService

    {
        Task<List<CabeceraCarreraDto>> ObtenerTodas();
        Task<CabeceraCarreraDto?> ObtenerPorId(int id);
        Task<ServiceResult> Crear(CabeceraCarreraDto dto);
        Task<bool> Editar(int id, CabeceraCarreraDto dto);
        Task<PagedResult<CabeceraCarreraDto>> GetAllPagedAsync(int page, int pageSize);
        Task<bool> Eliminar(int id);



    }   
}
