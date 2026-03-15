using Integraciones.Application.DTOs;
using Integraciones.Application.Interfaces;
using Integraciones.Domain.Entities;
using Integraciones.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Integraciones.Application.DTOs.EstadoComboDto;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace Integraciones.Application.Services
{
    public class UsuarioSevice : IUsuarioSevice
    {
        private readonly IntegracionesContext _dbContext;

        public UsuarioSevice(IntegracionesContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Usuario>> GetAllAsync()
        {
                return await _dbContext.Usuarios.ToListAsync();
        }

        public async Task<List<RolComboDto>> GetAllForComboRolesAsync()
        {
            var items = await _dbContext.TipoRol
                .AsNoTracking()
                .OrderBy(a => a.idTipoRol)
                .Select(x => new RolComboDto
                {
                    idTipoRol = x.idTipoRol,
                    txtCodigo = x.txtCodigo,
                    txtNombre = x.txtNombre,
                })
                .ToListAsync();

            return items;
        }

        public async Task<List<UsuarioComboDto>> GetUsersByRolCodigoAsync(string rolCodigo)
        {
            if (string.IsNullOrEmpty(rolCodigo))
                return new List<UsuarioComboDto>();

            var items = await _dbContext.Usuarios
                .AsNoTracking()
                .Where(u => u.TipoRol.txtCodigo == rolCodigo && u.txtestado == "A") // solo activos
                .OrderBy(u => u.txtNombres)
                .Select(u => new UsuarioComboDto
                {
                    idUsuario = u.idUsuario,
                    txtNombres = u.txtNombres,
                    txtApellidos = u.txtApellidos
                })
                .ToListAsync();

            return items;
        }


        public async Task<List<EstadoComboDto>> GetAllForComboEstadosAsync()
        {
            var items = await _dbContext.EstadosUsuarios
                .AsNoTracking()
                .OrderBy(a => a.txtCodigo)
                .Select(x => new EstadoComboDto
                {
                   
                    txtEstado = x.txtCodigo,
                    txtDescripcion = x.txtDescripcion,
                })
                .ToListAsync();

            return items;
        }

        public async Task<PagedResult<UsuarioDto>> GetAllPagedAsync(int page, int pageSize)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var query = from u in _dbContext.Usuarios.AsNoTracking()
                        join e in _dbContext.EstadosUsuarios
                            on u.txtestado equals e.txtCodigo into estados
                        from e in estados.DefaultIfEmpty()   // LEFT JOIN
                        select new UsuarioDto
                        {
                            idUsuario = u.idUsuario,
                            txtUsuario = u.txtUsuario,
                            txtClave = u.txtClave ?? "",
                            txtidentificacion = u.txtidentificacion ?? "",
                            txtNombres = u.txtNombres ?? "",
                            txtApellidos = u.txtApellidos ?? "",
                            idTipoRol = u.idTipoRol,
                            nombreRol = u.TipoRol != null ? (u.TipoRol.txtNombre ?? "") : "",
                            txtDireccion = u.txtDireccion ?? "",
                            txtTelefono = u.txtTelefono ?? "",
                            txtEmail = u.txtEmail ?? "",
                            txtestado = u.txtestado ?? "",

                            // 👇 NUEVO: descripción del estado
                            txtDescripcionEstado = e != null ? e.txtDescripcion ?? "" : ""
                        };

            var totalItems = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.idUsuario)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<UsuarioDto>
            {
                TotalItems = totalItems,
                Items = items
            };
        }

        public async Task<ServiceResult> AddAsync(UsuarioDto Dto)
        {
           
            try
            {

                bool existe = await _dbContext.Usuarios
                    .AnyAsync(i => i.txtidentificacion == Dto.txtidentificacion);

                if (existe)
                {
                    return new ServiceResult
                    {
                        Success = false,
                        Message = "Usuario con esa identificaón ya existe."
                    };
                }

                bool existeCodigo = await _dbContext.Usuarios
               .AnyAsync(u => u.txtUsuario == Dto.txtUsuario);

                if (existeCodigo)
                {
                    return new ServiceResult
                    {
                        Success = false,
                        Message = "Usuario con ese código ya existe."
                    };
                }
                var info = new Usuario
                {
                  
                    txtUsuario = Dto.txtUsuario.ToLower(),
                    txtClave = Dto.txtClave,
                    txtidentificacion = Dto.txtidentificacion,
                    txtNombres = Dto.txtNombres,
                    txtApellidos = Dto.txtApellidos,
                    idTipoRol = Dto.idTipoRol,
                    txtDireccion = Dto.txtDireccion,
                    txtTelefono =   Dto.txtTelefono,
                    txtEmail = Dto.txtEmail,
                    txtestado = "P",
                    txtUsuarioIngreso = Dto.txtUsuarioIngreso ?? string.Empty,
                    fcFechaIngreso = DateTime.Now,

                };

                _dbContext.Usuarios.Add(info);
                await _dbContext.SaveChangesAsync();

                return new ServiceResult
                {
                    Success = true,
                    Message = "Usuario creado exitosamente."
                };
            }
            
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = $"Error interno: {ex.Message}"
                };
            }

        }
        public async Task<UsuarioDto?> GetByIDAsync(int id)
    {
            return await _dbContext.Usuarios
             .AsNoTracking()
             .Where(u => u.idUsuario == id)
             .Select(u => new UsuarioDto
             {
                 idUsuario = u.idUsuario,
                 txtUsuario = u.txtUsuario,
                 txtClave = u.txtClave,
                 txtidentificacion = u.txtidentificacion,
                 txtNombres = u.txtNombres,
                 txtApellidos = u.txtApellidos,
                 idTipoRol = u.idTipoRol,
                 nombreRol = u.TipoRol != null ? u.TipoRol.txtNombre : null,
                 txtDireccion = u.txtDireccion,
                 txtTelefono = u.txtTelefono,
                 txtEmail = u.txtEmail,
                 txtUsuarioIngreso = u.txtUsuarioIngreso,
                 fcFechaIngreso = u.fcFechaIngreso,
                 txtUsuarioAprueba = u.txtUsuarioAprueba,
                 fcfechaAprobacion = u.fcfechaAprobacion,
                 txtUsuarioModifica = u.txtUsuarioModifica,
                 fcFechaModifica = u.fcFechaModifica,
                 txtestado = u.txtestado
             })
             .SingleOrDefaultAsync();
        }
        public async Task<Usuario?> GetByIdentificacionAsync(string identificacion)
    {
            /*return await _dbContext.Identificaciones.FindAsync(id);*/

            return await _dbContext.Usuarios
            .FirstOrDefaultAsync(i => i.txtidentificacion == identificacion);


        }
        public async Task<bool> UpdateAsync1(int id, UsuarioDto dto)
    {
        var aseguradora = await _dbContext.Usuarios.FindAsync(id);
        if (aseguradora == null)
            return false;

        _dbContext.Entry(aseguradora).CurrentValues.SetValues(dto);
        await _dbContext.SaveChangesAsync();
        return true;
    }
        public async Task<bool> UpdateAsync(int id, UsuarioDto Dto)
        {
            //var Info = await _dbContext.Usuarios.FirstOrDefaultAsync(c => c.idUsuario == id);

            try
            {
                var Info = await _dbContext.Usuarios.FirstOrDefaultAsync(c => c.idUsuario == id);

                if (Info == null)
                    return false;

                var estado = Dto.txtestado ?? string.Empty;

                Info.txtUsuario = Dto.txtUsuario;
                Info.txtClave = Dto.txtClave;
                Info.txtidentificacion = Dto.txtidentificacion;
                Info.txtNombres = Dto.txtNombres;
                Info.txtApellidos = Dto.txtApellidos;
                Info.idTipoRol = Dto.idTipoRol;
                Info.txtDireccion = Dto.txtDireccion;
                Info.txtTelefono = Dto.txtTelefono;
                Info.txtEmail = Dto.txtEmail;
                Info.txtestado = estado;
                Info.fcFechaModifica = DateTime.Now;
                Info.txtUsuarioModifica = Dto.txtUsuarioModifica;
                if (estado == "P")
                {
                    Info.fcfechaAprobacion = DateTime.Now;
                    Info.txtUsuarioAprueba = Dto.txtUsuarioModifica;
                }
                else
                {
                    Info.fcfechaAprobacion = null;
                    Info.txtUsuarioAprueba = null;
                }


            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
                Console.WriteLine(ex.StackTrace);
                throw;
            }

            


            await _dbContext.SaveChangesAsync();
            return true;
        }
      
    }
}