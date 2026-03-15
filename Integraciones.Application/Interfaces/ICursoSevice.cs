using Integraciones.Application.DTOs;
using Integraciones.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Application.Interfaces
{
    public interface ICursoSevice
    {
        Task<List<Curso>> GetAllAsync();
        Task<List<CursoComboDto>> GetAllForComboAsync();
        Task<ServiceResult> AddAsync(CursoDto Dto);
        Task<Curso?> GetByIDAsync(int id);
        Task<bool> UpdateAsync(int id, CursoDto Dto);
        Task<bool> DeleteAsync(int id);
        Task<PagedResult<CursoDto>> GetAllPagedAsync(int page, int pageSize);




    }   
}
