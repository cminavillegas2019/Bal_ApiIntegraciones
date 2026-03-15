using Integraciones.Application.DTOs;
using Integraciones.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integraciones.Application.Interfaces
{
    public interface IProductoService
    {
        Task<List<Producto>> GetAllAsync();
        Task<ServiceResult> AddAsync(ProductoDto ProductoDto);
        Task<Producto?> GetByIDAsync(int id);
        Task<bool> UpdateAsync(int id, ProductoDto ProductoDto);
        Task<bool> DeleteAsync(int id);
        Task<PagedResult<ProductoDto>> GetAllPagedAsync(int page, int pageSize);




    }   
}
