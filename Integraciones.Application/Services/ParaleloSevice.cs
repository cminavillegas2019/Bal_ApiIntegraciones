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
    public class ParaleloSevice : IParaleloService
    {
        private readonly IntegracionesContext _dbContext;
            
        public ParaleloSevice(IntegracionesContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Paralelo>> GetAllAsync()
        {
                return await _dbContext.Paralelos.ToListAsync();
        }

        public async Task<List<ParaleloComboDto>> GetAllForComboAsync()
        {
            var items = await _dbContext.Paralelos
                .AsNoTracking()
                .Where(a => a.txtestado) // solo activas
                .OrderBy(a => a.txtDescripcion)
                .Select(x => new ParaleloComboDto
                {
                    idParalelo = x.idParalelo,
                    txtDescripcion = x.txtDescripcion,
                })  
                .ToListAsync();

            return items;
        }
        public async Task<PagedResult<ParaleloDto>> GetAllPagedAsync(int page, int pageSize)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var query = _dbContext.Paralelos.AsNoTracking();

            var sql = query.OrderByDescending(x => x.idParalelo).Skip((page - 1) * pageSize).Take(pageSize).Select(x => x.idParalelo).ToQueryString(); 
            Console.WriteLine(sql);

            var totalItems = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.idParalelo)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new ParaleloDto
                {
                    idParalelo = x.idParalelo,
                    txtDescripcion = x.txtDescripcion,
                    txtestado = x.txtestado,
                 
                })
                .ToListAsync();

            return new PagedResult<ParaleloDto>
            {
                TotalItems = totalItems,
                Items = items
            };
        }

        public async Task<ServiceResult> AddAsync(ParaleloDto Dto)
        {
           
            try
            {

                bool existe = await _dbContext.Paralelos
                    .AnyAsync(i => i.txtDescripcion == Dto.txtDescripcion);

                if (existe)
                {
                    return new ServiceResult
                    {
                        Success = false,
                        Message = "El Paralelo ya existe."
                    };
                }

                var info = new Paralelo
                {
                  
                    txtDescripcion = Dto.txtDescripcion,
                    txtestado = true,
                    txtUsuarioIngreso = Dto.txtUsuarioIngreso ?? string.Empty,
                    fcFechaIngreso = DateTime.Now,


                };

                _dbContext.Paralelos.Add(info);
                await _dbContext.SaveChangesAsync();

                return new ServiceResult
                {
                    Success = true,
                    Message = "Curs creado exitosamente."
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
        public async Task<Paralelo?> GetByIDAsync(int id)
    {
    
        return await _dbContext.Paralelos.FirstOrDefaultAsync(i => i.idParalelo == id);

                                                                              
    }

        public async Task<bool> UpdateAsync1(int id, ParaleloDto dto)
    {
        var info = await _dbContext.Paralelos.FindAsync(id);
        if (info == null)
            return false;

        _dbContext.Entry(info).CurrentValues.SetValues(dto);
        await _dbContext.SaveChangesAsync();
        return true;
    }
        public async Task<bool> UpdateAsync(int id, ParaleloDto Dto)
        {
            var info = await _dbContext.Paralelos.FirstOrDefaultAsync(c => c.idParalelo == id);
            if (info == null)
                return false;

            info.idParalelo = Dto.idParalelo;
            info.txtestado = Dto.txtestado;
            info.txtUsuarioModifica = Dto.txtUsuarioIngreso ?? string.Empty;
            info.fcFechaModifica = DateTime.Now;
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var info = await _dbContext.Paralelos.FindAsync(id);
            if (info == null)
                return false;

            _dbContext.Paralelos.Remove(info);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}