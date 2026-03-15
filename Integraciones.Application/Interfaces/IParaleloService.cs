using Integraciones.Application.DTOs;
using Integraciones.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Application.Interfaces
{
    public interface IParaleloService
    {
        Task<List<Paralelo>> GetAllAsync();
        Task<List<ParaleloComboDto>> GetAllForComboAsync();
        Task<ServiceResult> AddAsync(ParaleloDto Dto);
        Task<Paralelo?> GetByIDAsync(int id);
        Task<bool> UpdateAsync(int id, ParaleloDto Dto);
        Task<bool> DeleteAsync(int id);
        Task<PagedResult<ParaleloDto>> GetAllPagedAsync(int page, int pageSize);




    }   
}
