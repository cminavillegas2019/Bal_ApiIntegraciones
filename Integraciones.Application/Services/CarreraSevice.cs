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
    public class CarreraService : ICarreraService
    {
        private readonly IntegracionesContext _context;

        public CarreraService(IntegracionesContext context)
        {
            _context = context;
        }

        //public async Task<List<
        //>> GetUsersByRolCodigoAsync(string rolCodigo)
        //{
        //    if (string.IsNullOrEmpty(rolCodigo))
        //        return new List<UsuarioComboDto>();

        //    var items = await _context.Usuarios
        //        .Where(u => u.TipoRol.txtCodigo == rolCodigo && u.txtestado == "A")
        //        .OrderBy(u => u.txtNombres)
        //        .Select(u => new UsuarioComboDto
        //        {
        //            idUsuario = u.idUsuario,
        //            txtNombres = u.txtNombres,
        //            txtApellidos = u.txtApellidos,
                   
        //        })
        //        .ToListAsync();

        //    return items;
        //}

        // =========================
        // LISTAR
        // =========================
        public async Task<List<CabeceraCarreraDto>> ObtenerTodas()
        {
            var lista = await _context.CabeceraCarreras
                .Include(x => x.Detalles)
                .ToListAsync();

            return lista.Select(c => new CabeceraCarreraDto
            {
                idCarrera = c.idCarrera,
                idUsuarioChofer = c.idUsuarioChofer,
                fcFecha = c.fcFecha,
                txtHora = c.txtHora,
                idInstitucion = c.idInstitucion,
                fcFechaIngreso = c.fcFechaIngreso,
                txtUsuarioIngreso = c.txtUsuarioIngreso,
                fcFechaModifica = c.fcFechaModifica,
                txtUsuarioModifica = c.txtUsuarioModifica,
                txtestado = c.txtestado,

                Detalles = c.Detalles.Select(d => new DetalleCarreraDto
                {
                    idCarreraDetalle = d.idCarreraDetalle,
                    idCarrera = d.idCarrera,
                    txtNombrePersona = d.txtNombrePersona,
                    txtDestino = d.txtDestino,
                    txDescripcion = d.txDescripcion
                }).ToList()

            }).ToList();
        }
        public async Task<PagedResult<CabeceraCarreraDto>> GetAllPagedAsync(int page, int pageSize)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var query = _context.CabeceraCarreras.AsNoTracking();

            var totalItems = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.idCarrera)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CabeceraCarreraDto
                {
                    idCarrera = c.idCarrera,
                    idUsuarioChofer = c.idUsuarioChofer,
                    NombreChofer = c.Chofer != null ? c.Chofer.txtNombres : string.Empty,
                    fcFecha = c.fcFecha,
                    txtHora = c.txtHora,
                    idInstitucion = c.idInstitucion,
                    NombreInstitucion = c.Institucion != null ? c.Institucion.txtNombre : string.Empty,
                    fcFechaIngreso = c.fcFechaIngreso,
                    txtUsuarioIngreso = c.txtUsuarioIngreso,
                    txtestado = c.txtestado,

                    Detalles = c.Detalles.Select(d => new DetalleCarreraDto
                    {
                        idCarreraDetalle = d.idCarreraDetalle,
                        idCarrera = d.idCarrera,
                        txtNombrePersona = d.txtNombrePersona,
                        txtDestino = d.txtDestino,
                        txDescripcion = d.txDescripcion
                    }).ToList()
                })
                .ToListAsync();

            return new PagedResult<CabeceraCarreraDto>
            {
                TotalItems = totalItems,
                Items = items
            };
        }

        // =========================
        // OBTENER POR ID
        // =========================
        public async Task<CabeceraCarreraDto?> ObtenerPorId(int id)
        {
            var c = await _context.CabeceraCarreras
                .Include(x => x.Detalles)
                .FirstOrDefaultAsync(x => x.idCarrera == id);

            if (c == null)
                return null;

            return new CabeceraCarreraDto
            {
                idCarrera = c.idCarrera,
                idUsuarioChofer = c.idUsuarioChofer,
                fcFecha = c.fcFecha,
                txtHora = c.txtHora,
                idInstitucion = c.idInstitucion,
                fcFechaIngreso = c.fcFechaIngreso,
                txtUsuarioIngreso = c.txtUsuarioIngreso,
                fcFechaModifica = c.fcFechaModifica,
                txtUsuarioModifica = c.txtUsuarioModifica,
                txtestado = c.txtestado,
                Detalles = c.Detalles.Select(d => new DetalleCarreraDto
                {
                    idCarreraDetalle = d.idCarreraDetalle,
                    idCarrera = d.idCarrera,
                    txtNombrePersona = d.txtNombrePersona,
                    txtDestino = d.txtDestino,
                    txDescripcion = d.txDescripcion

                }).ToList()
            };
        }

        // =========================
        // CREAR
        // =========================
        public async Task<ServiceResult> Crear(CabeceraCarreraDto dto)
        {
            try
            {
                var cabecera = new CabeceraCarrera
                {
                    idUsuarioChofer = dto.idUsuarioChofer,
                    fcFecha = dto.fcFecha,
                    txtHora = dto.txtHora,
                    idInstitucion = dto.idInstitucion,
                    fcFechaIngreso = DateTime.Now,
                    txtUsuarioIngreso = dto.txtUsuarioIngreso,
                    txtestado = dto.txtestado,
                    Detalles = dto.Detalles?.Select(d => new DetalleCarrera
                    {
                        txtNombrePersona = d.txtNombrePersona,
                        txtDestino = d.txtDestino,
                        txDescripcion = d.txDescripcion
                    }).ToList() ?? new List<DetalleCarrera>()
                };

                _context.CabeceraCarreras.Add(cabecera);
                await _context.SaveChangesAsync();

                return new ServiceResult
                {
                    Success = true,
                    Message = $"Carrera creada correctamente. ID: {cabecera.idCarrera}"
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
        public async Task<bool> Editar(int id, CabeceraCarreraDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var cabecera = await _context.CabeceraCarreras
                    .Include(x => x.Detalles)
                    .FirstOrDefaultAsync(x => x.idCarrera == id);

                if (cabecera == null)
                    return false;

                // 🔵 Actualizar cabecera
                cabecera.idUsuarioChofer = dto.idUsuarioChofer;
                cabecera.fcFecha = dto.fcFecha;
                cabecera.txtHora = dto.txtHora;
                cabecera.idInstitucion = dto.idInstitucion;
                cabecera.fcFechaModifica = DateTime.Now;
                cabecera.txtUsuarioModifica = dto.txtUsuarioModifica;
                cabecera.txtestado = dto.txtestado;

                // 🔴 Eliminar detalles actuales (ENTIDADES)
                _context.DetalleCarreras.RemoveRange(cabecera.Detalles);

                // 🟢 Insertar nuevos detalles (MAPEAR DTO → ENTIDAD)
                if (dto.Detalles != null && dto.Detalles.Any())
                {
                    var nuevosDetalles = dto.Detalles.Select(d => new DetalleCarrera
                    {
                        idCarreraDetalle = d.idCarreraDetalle,
                        idCarrera = d.idCarrera,
                        txtNombrePersona = d.txtNombrePersona,
                        txtDestino = d.txtDestino,
                        txDescripcion = d.txDescripcion

                    }).ToList();

                    await _context.DetalleCarreras.AddRangeAsync(nuevosDetalles);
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