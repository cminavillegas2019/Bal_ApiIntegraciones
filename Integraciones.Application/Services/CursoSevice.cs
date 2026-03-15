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
    public class CursoSevice : ICursoSevice
    {
        private readonly IntegracionesContext _dbContext;

        public CursoSevice(IntegracionesContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Curso>> GetAllAsync()
        {
                return await _dbContext.Cursos.ToListAsync();
        }

        public async Task<List<CursoComboDto>> GetAllForComboAsync()
        {
            var items = await _dbContext.Cursos
                .AsNoTracking()
                .Where(a => a.txtestado) // solo activas
                .OrderBy(a => a.txtDescripcion)
                .Select(x => new CursoComboDto
                {
                    idCurso = x.idCurso,
                    txtDescripcion = x.txtDescripcion,
                })  
                .ToListAsync();

            return items;
        }
        public async Task<PagedResult<CursoDto>> GetAllPagedAsync(int page, int pageSize)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var query = _dbContext.Cursos.AsNoTracking();

            var sql = query.OrderByDescending(x => x.idCurso).Skip((page - 1) * pageSize).Take(pageSize).Select(x => x.idCurso).ToQueryString(); 
            Console.WriteLine(sql);

            var totalItems = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.idCurso)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new CursoDto
                {
                    idCurso = x.idCurso,
                    txtDescripcion = x.txtDescripcion,
                    txtestado = x.txtestado,
                 
                })
                .ToListAsync();

            return new PagedResult<CursoDto>
            {
                TotalItems = totalItems,
                Items = items
            };
        }

        public async Task<ServiceResult> AddAsync(CursoDto Dto)
        {
           
            try
            {

                bool existe = await _dbContext.Cursos
                    .AnyAsync(i => i.txtDescripcion == Dto.txtDescripcion);

                if (existe)
                {
                    return new ServiceResult
                    {
                        Success = false,
                        Message = "El Curso ya existe."
                    };
                }

                var info = new Curso
                {
                  
                    txtDescripcion = Dto.txtDescripcion,
                    txtestado = true,
                    txtUsuarioIngreso = Dto.txtUsuarioIngreso ?? string.Empty,
                    fcFechaIngreso = DateTime.Now,


                };

                _dbContext.Cursos.Add(info);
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
        public async Task<Curso?> GetByIDAsync(int id)
    {
    
        return await _dbContext.Cursos.FirstOrDefaultAsync(i => i.idCurso == id);

                                                                              
    }

        public async Task<bool> UpdateAsync1(int id, CursoDto dto)
    {
        var info = await _dbContext.Cursos.FindAsync(id);
        if (info == null)
            return false;

        _dbContext.Entry(info).CurrentValues.SetValues(dto);
        await _dbContext.SaveChangesAsync();
        return true;
    }
        public async Task<bool> UpdateAsync(int id, CursoDto Dto)
        {
            var info = await _dbContext.Cursos.FirstOrDefaultAsync(c => c.idCurso == id);
            if (info == null)
                return false;

            info.txtDescripcion = Dto.txtDescripcion;
            info.txtestado = Dto.txtestado;
            info.txtUsuarioModifica = Dto.txtUsuarioIngreso ?? string.Empty;
            info.fcFechaModifica = DateTime.Now;
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var info = await _dbContext.Cursos.FindAsync(id);
            if (info == null)
                return false;

            _dbContext.Cursos.Remove(info);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}