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
    public class RutaSevice : IRutaSevice
    {
        private readonly IntegracionesContext _context;

        public RutaSevice(IntegracionesContext context)
        {
            _context = context;
        }

        

        // =========================
        // LISTAR
        // =========================
        public async Task<List<RutaDto>> ObtenerTodas()
        {
            var lista = await _context.Rutas
                .Include(x => x.Detalles)
                .ToListAsync();

            return lista.Select(c => new RutaDto
            {
                idRuta = c.idRuta,
                txtCodigo = c.txtCodigo,
                txtDescripcion = c.txtDescripcion,
                idUsuarioChofer = c.idUsuarioChofer,
                idInstitucion = c.idInstitucion,
                fcFechaIngreso = c.fcFechaIngreso,
                txtUsuarioIngreso = c.txtUsuarioIngreso,
                fcFechaModifica = c.fcFechaModifica,
                txtUsuarioModifica = c.txtUsuarioModifica,
                txtEstado = c.txtEstado,

                Detalles = c.Detalles.Select(d => new RutaDetalleDto
                {
                    idDetalleRuta = d.idDetalleRuta,
                    idRuta = d.idRuta,
                    idAlumno = d.idAlumno
                }).ToList()

            }).ToList();
        }
        public async Task<PagedResult<RutaDto>> GetAllPagedAsync(int page, int pageSize)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var query = _context.Rutas.AsNoTracking().Include(r => r.Detalles).ThenInclude(d => d.Alumno);  // 🔹 Solo incluimos Alumno en la colección


            var totalItems = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.idRuta)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new RutaDto
                {
                    idRuta = c.idRuta,
                    txtCodigo = c.txtCodigo,
                    txtDescripcion = c.txtDescripcion,
                    idUsuarioChofer = c.idUsuarioChofer,
                    NombreChofer = c.Chofer != null ? c.Chofer.txtNombres : string.Empty,
                    idInstitucion = c.idInstitucion,
                    NombreInstitucion = c.Institucion != null ? c.Institucion.txtNombre : string.Empty,
                    fcFechaIngreso = c.fcFechaIngreso,
                    txtUsuarioIngreso = c.txtUsuarioIngreso,
                    txtEstado = c.txtEstado,

                    Detalles = c.Detalles.Select(d => new RutaDetalleDto
                    {
                        idDetalleRuta = d.idDetalleRuta,
                        idRuta = d.idRuta,
                        idAlumno = d.idAlumno,
                        NombreAlumno = d.Alumno != null ? d.Alumno.txtNombre + ' ' + d.Alumno.txtApellidos : string.Empty  // 🔹 Nombre del alumno
                    }).ToList()
                })
                .ToListAsync();

            return new PagedResult<RutaDto>
            {
                TotalItems = totalItems,
                Items = items
            };
        }

        // =========================
        // OBTENER POR ID
        // =========================
        public async Task<RutaDto?> ObtenerPorId(int id)
        {
            // 🔹 Consulta con detalles y alumnos incluidos
            var ruta = await _context.Rutas
                .AsNoTracking()  // Solo lectura, no se rastrean cambios
                .Include(r => r.Detalles)
                    .ThenInclude(d => d.Alumno) // Incluye el Alumno en cada detalle
                .FirstOrDefaultAsync(r => r.idRuta == id);

            if (ruta == null)
                return null;

            // 🔹 Mapear a DTO
            var rutaDto = new RutaDto
            {
                idRuta = ruta.idRuta,
                txtCodigo = ruta.txtCodigo,
                txtDescripcion = ruta.txtDescripcion,
                idUsuarioChofer = ruta.idUsuarioChofer,
                idInstitucion = ruta.idInstitucion,
                fcFechaIngreso = ruta.fcFechaIngreso,
                txtUsuarioIngreso = ruta.txtUsuarioIngreso,
                fcFechaModifica = ruta.fcFechaModifica,
                txtUsuarioModifica = ruta.txtUsuarioModifica,
                txtEstado = ruta.txtEstado,
                Detalles = ruta.Detalles.Select(d => new RutaDetalleDto
                {
                    idDetalleRuta = d.idDetalleRuta,
                    idRuta = d.idRuta,
                    idAlumno = d.idAlumno,
                    NombreAlumno = d.Alumno != null
                        ? $"{d.Alumno.txtNombre} {d.Alumno.txtApellidos}"
                        : string.Empty
                }).ToList()
            };

            return rutaDto;
        }


        // =========================
        // CREAR
        // =========================
        public async Task<ServiceResult> Crear(RutaDto dto)
        {
            try
            {
                var ruta = new Ruta
                {
                    idUsuarioChofer = dto.idUsuarioChofer,
                    txtCodigo = dto.txtCodigo,  
                    txtDescripcion = dto.txtDescripcion,
                    idInstitucion = dto.idInstitucion,
                    fcFechaIngreso = DateTime.Now,
                    txtUsuarioIngreso = dto.txtUsuarioIngreso,
                    txtEstado = dto.txtEstado,
                    Detalles = dto.Detalles != null
                    ? dto.Detalles.Select(d => new RutaDetalle
                    {
                        idAlumno = d.idAlumno
                    }).ToList()
                    : new List<RutaDetalle>()
                };

                _context.Rutas.Add(ruta);
                await _context.SaveChangesAsync();

                return new ServiceResult
                {
                    Success = true,
                    Message = $"Carrera creada correctamente. ID: {ruta.idRuta}"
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

        // =========================
        // EDITAR
        // =========================
        public async Task<bool> Editar(int id, RutaDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var ruta = await _context.Rutas
                    .Include(x => x.Detalles)
                    .FirstOrDefaultAsync(x => x.idRuta == id);

                if (ruta == null)
                    return false;

                // 🔵 Actualizar cabecera
                ruta.idUsuarioChofer = dto.idUsuarioChofer;
                ruta.txtCodigo = dto.txtCodigo;
                ruta.txtDescripcion = dto.txtDescripcion;
                ruta.idInstitucion = dto.idInstitucion;
                ruta.fcFechaModifica = DateTime.Now;
                ruta.txtUsuarioModifica = dto.txtUsuarioModifica;
                ruta.txtEstado = dto.txtEstado;

                // 🔴 Eliminar detalles actuales (ENTIDADES)
                _context.RutaDetalle.RemoveRange(ruta.Detalles);

                // 🟢 Insertar nuevos detalles (MAPEAR DTO → ENTIDAD)
                if (dto.Detalles != null && dto.Detalles.Any())
                {
                    var nuevosDetalles = dto.Detalles.Select(d => new RutaDetalle
                    {
                        idDetalleRuta = d.idDetalleRuta,
                        idRuta = d.idRuta,
                        idAlumno = d.idAlumno
                       

                    }).ToList();

                    await _context.RutaDetalle.AddRangeAsync(nuevosDetalles);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        // =========================
// ELIMINAR (FÍSICO)
// =========================
public async Task<bool> Eliminar(int id)
{
    using var transaction = await _context.Database.BeginTransactionAsync();

    try
    {
        var cabecera = await _context.CabeceraCarreras
            .Include(x => x.Detalles)
            .FirstOrDefaultAsync(x => x.idCarrera == id);

        if (cabecera == null)
            return false;

        // 🔴 Primero eliminar detalles
        _context.DetalleCarreras.RemoveRange(cabecera.Detalles);

        // 🔴 Luego eliminar cabecera
        _context.CabeceraCarreras.Remove(cabecera);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return true;
    }
    catch
    {
        await transaction.RollbackAsync();
        return false;
    }
}



    }


}