using Integraciones.Application.DTOs;
using Integraciones.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Application.Interfaces
{
    public interface IInstitucionSevice
    {
        Task<List<Institucion>> GetAllAsync();
        Task<List<InstitucionComboDto>> GetAllForComboAsync();
        Task<ServiceResult> AddAsync(InstitucionDto Dto);
        Task<Institucion?> GetByIDAsync(int id);
        Task<bool> UpdateAsync(int id, InstitucionDto Dto);
        Task<bool> DeleteAsync(int id);
        Task<PagedResult<InstitucionDto>> GetAllPagedAsync(int page, int pageSize);




    }   
}
