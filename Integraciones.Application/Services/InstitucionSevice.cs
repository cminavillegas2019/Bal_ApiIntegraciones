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
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace Integraciones.Application.Services
{
    public class InstitucionSevice : IInstitucionSevice
    {
        private readonly IntegracionesContext _dbContext;

        public InstitucionSevice(IntegracionesContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Institucion>> GetAllAsync()
        {
                return await _dbContext.Instituciones.ToListAsync();
        }

        public async Task<List<InstitucionComboDto>> GetAllForComboAsync()
        {
            var items = await _dbContext.Instituciones
                .AsNoTracking()
                .Where(a => a.txtestado) // solo activas
                .OrderBy(a => a.txtNombre)
                .Select(x => new InstitucionComboDto
                {
                    idInstitucion = x.idInstitucion,
                    txtNombre = x.txtNombre,
                })  
                .ToListAsync();

            return items;
        }
        public async Task<PagedResult<InstitucionDto>> GetAllPagedAsync(int page, int pageSize)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var query = _dbContext.Instituciones.AsNoTracking();

            var sql = query.OrderByDescending(x => x.idInstitucion).Skip((page - 1) * pageSize).Take(pageSize).Select(x => x.idInstitucion).ToQueryString(); 
            Console.WriteLine(sql);

            var totalItems = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.idInstitucion)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new InstitucionDto
                {
                    idInstitucion = x.idInstitucion,
                    txtCodigo = x.txtCodigo,
                    txtNombre = x.txtNombre,
                    txtestado = x.txtestado,
                    txtDireccion = x.txtDireccion,
                    Longitud = x.Longitud,
                    Latitud = x.Latitud,
                    
                })
                .ToListAsync();

            return new PagedResult<InstitucionDto>
            {
                TotalItems = totalItems,
                Items = items
            };
        }

        public async Task<ServiceResult> AddAsync(InstitucionDto Dto)
        {
           
            try
            {

                bool existe = await _dbContext.Instituciones
                    .AnyAsync(i => i.txtNombre == Dto.txtNombre);

                if (existe)
                {
                    return new ServiceResult
                    {
                        Success = false,
                        Message = "La Institución ya existe."
                    };
                }

                var info = new Institucion
                {
                  
                    txtCodigo = Dto.txtCodigo,
                    txtNombre = Dto.txtNombre,
                    txtDireccion =  Dto.txtDireccion,
                    Longitud = Dto.Longitud,
                    Latitud = Dto.Latitud,
                    txtestado = true,
                    txtUsuarioIngreso = Dto.txtUsuarioIngreso ?? string.Empty,
                    fcFechaIngreso = DateTime.Now,


                };

                _dbContext.Instituciones.Add(info);
                await _dbContext.SaveChangesAsync();

                return new ServiceResult
                {
                    Success = true,
                    Message = "Institucion creada exitosamente."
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
        public async Task<Institucion?> GetByIDAsync(int id)
    {
    
        return await _dbContext.Instituciones.FirstOrDefaultAsync(i => i.idInstitucion == id);

                                                                              
    }

        public async Task<bool> UpdateAsync1(int id, InstitucionDto dto)
    {
        var info = await _dbContext.Instituciones.FindAsync(id);
        if (info == null)
            return false;

        _dbContext.Entry(info).CurrentValues.SetValues(dto);
        await _dbContext.SaveChangesAsync();
        return true;
    }
        public async Task<bool> UpdateAsync(int id, InstitucionDto Dto)
        {
            var info = await _dbContext.Instituciones.FirstOrDefaultAsync(c => c.idInstitucion == id);
            if (info == null)
                return false;

            info.txtCodigo = Dto.txtCodigo;
            info.txtNombre = Dto.txtNombre;
            info.txtestado = Dto.txtestado;
            info.txtDireccion = Dto.txtDireccion;
            info.Latitud = Dto.Latitud;
            info.Longitud = Dto.Longitud;
            info.txtUsuarioModifica = Dto.txtUsuarioIngreso ?? string.Empty;
            info.fcFechaModifica = DateTime.Now;
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var info = await _dbContext.Instituciones.FindAsync(id);
            if (info == null)
                return false;

            _dbContext.Instituciones.Remove(info);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}