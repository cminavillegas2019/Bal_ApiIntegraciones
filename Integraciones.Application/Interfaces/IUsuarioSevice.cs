using Integraciones.Application.DTOs;
using Integraciones.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Integraciones.Application.DTOs.EstadoComboDto;

namespace Integraciones.Application.Interfaces
{
    public interface IUsuarioSevice
    {
        Task<List<Usuario>> GetAllAsync();
        Task<List<RolComboDto>> GetAllForComboRolesAsync();
        Task<List<EstadoComboDto>> GetAllForComboEstadosAsync();
        Task<ServiceResult> AddAsync(UsuarioDto UsuarioDto);
        Task<UsuarioDto?> GetByIDAsync(int id);
        Task<Usuario?> GetByIdentificacionAsync(string Identificacion);
        Task<bool> UpdateAsync(int id, UsuarioDto UsuarioDto);
    
        Task<PagedResult<UsuarioDto>> GetAllPagedAsync(int page, int pageSize);
        Task<List<UsuarioComboDto>> GetUsersByRolCodigoAsync(string rolCodigo);




    }   
}
