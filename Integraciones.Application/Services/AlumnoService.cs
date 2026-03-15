using Integraciones.Application.DTOs;
using Integraciones.Application.Interfaces;
using Integraciones.Domain.Entities;
using Integraciones.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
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
    public class AlumnoService : IAlumnosSevice
    {
        private readonly IntegracionesContext _context;
        private readonly IConfiguration _configuration;

        public AlumnoService(IntegracionesContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }


        public async Task<PagedResult<AlumnoDto>> GetAllPagedAsync(int page, int pageSize)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var query = _context.Alumnos.AsNoTracking();

            var totalItems = await query.CountAsync();
          
            var items = await query
                .OrderByDescending(x => x.idAlumno)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new AlumnoDto
                {
                    idAlumno = c.idAlumno,
                    txtIdentificacion = c.txtIdentificacion,
                    txtNombre = c.txtNombre,
                    txtApellidos = c.txtApellidos,
                    idInstitucion = c.idInstitucion,
                    NombreInstitucion = c.Institucion != null ? c.Institucion.txtNombre : string.Empty,
                    idRepresentante = c.idRepresentante,
                    NombreRepresentante = c.Representante != null ? c.Representante.txtNombres + " " + c.Representante.txtApellidos : string.Empty,
                    idCurso = c.idCurso ,
                    DescripcionCurso = c.Curso != null ? c.Curso.txtDescripcion : string.Empty,
                    idParalelo = c.idParalelo ,
                    DescripcionParalelo = c.Paralelo != null ? c.Paralelo.txtDescripcion : string.Empty,
                    txtDireccion = c.txtDireccion,
                    Longitud = c.Longitud,
                    Latitud = c.Latitud,
                    txtFoto = c.txtFoto,
                    fcFechaIngreso = c.fcFechaIngreso,
                    txtUsuarioIngreso = c.txtUsuarioIngreso,
                    txtEstado = c.txtEstado,

                })
                .ToListAsync();

            return new PagedResult<AlumnoDto>
            {
                TotalItems = totalItems,
                Items = items
            };
        }

        // =========================
        // OBTENER POR ID
        // =========================
        public async Task<AlumnoDto?> ObtenerPorId(int id)
        {
            var c = await _context.Alumnos
                .FirstOrDefaultAsync(x => x.idAlumno == id);

            if (c == null)
                return null;

             var baseUrl = _configuration["ApiSettings:BaseUrl"];

            return new AlumnoDto
            {
       

                idAlumno = c.idAlumno,
                txtIdentificacion = c.txtIdentificacion,
                txtNombre = c.txtNombre,
                txtApellidos = c.txtApellidos,
                idInstitucion = c.idInstitucion,
                NombreInstitucion = c.Institucion != null ? c.Institucion.txtNombre : string.Empty,
                idRepresentante = c.idRepresentante,
                NombreRepresentante = c.Representante != null ? c.Representante.txtNombres + " " + c.Representante.txtApellidos : string.Empty,
                idCurso = c.idCurso,
                DescripcionCurso = c.Curso != null ? c.Curso.txtDescripcion : string.Empty,
                idParalelo = c.idParalelo,
                DescripcionParalelo = c.Paralelo != null ? c.Paralelo.txtDescripcion : string.Empty,
                txtDireccion = c.txtDireccion,
                Longitud = c.Longitud,
                Latitud = c.Latitud,
                txtFoto = string.IsNullOrEmpty(c.txtFoto)? "" : $"{baseUrl}/fotos/{c.txtFoto}",
                fcFechaIngreso = c.fcFechaIngreso,
                txtUsuarioIngreso = c.txtUsuarioIngreso,
                txtEstado = c.txtEstado,


            };
        }

        // =========================
        // OBTENER POR INSTITUCION
        // =========================
        public async Task<List<AlumnoRutaSelectDto>> ObtenerPorInstitucion(int id)
        {


            // 🔹 Obtiene todos los IDs de alumnos que ya están en una ruta activa
            var alumnosEnRutas = await _context.RutaDetalle
                .Include(d => d.ruta)
                .Where(d => d.ruta.txtEstado == true)   // Solo rutas activas
                .Select(d => d.idAlumno)
                .Distinct()
                .ToListAsync();

            // 🔹 Trae solo los alumnos de la institución que NO están en otra ruta activa
            return await _context.Alumnos
                .Where(a => a.idInstitucion == id
                            && a.txtEstado // si txtEstado es bool
                            && !alumnosEnRutas.Contains(a.idAlumno))  // 🔹 Excluir duplicados
                .Select(a => new AlumnoRutaSelectDto
                {
                    IdAlumno = a.idAlumno,
                    NombreCompleto = (a.txtNombre ?? "") + " " + (a.txtApellidos ?? "")
                })
                .ToListAsync();

            
        }
        // =========================
        // CREAR
        // =========================
        public async Task<ServiceResult> Crear(AlumnoDto dto, IFormFile? FotoArchivo)
        {
            try
            {
                bool existe;

                if (!string.IsNullOrWhiteSpace(dto.txtIdentificacion))
                {
                    existe = await _context.Alumnos
                        .AnyAsync(a => a.txtIdentificacion == dto.txtIdentificacion);
                }
                else
                {
                    existe = await _context.Alumnos.AnyAsync(a =>
                        a.txtNombre == dto.txtNombre &&
                        a.txtApellidos == dto.txtApellidos &&
                        a.idInstitucion == dto.idInstitucion &&
                        a.idCurso == dto.idCurso &&
                        a.idParalelo == dto.idParalelo
                    );
                }

                if (existe)
                {
                    return new ServiceResult
                    {
                        Success = false,
                        Message = "El alumno ya se encuentra registrado."
                    };
                }

                var alumno = new Alumno
                {
                    txtIdentificacion = dto.txtIdentificacion,
                    txtNombre = dto.txtNombre,
                    txtApellidos = dto.txtApellidos,
                    idInstitucion = dto.idInstitucion,
                    idRepresentante = dto.idRepresentante,
                    idCurso = dto.idCurso,
                    idParalelo = dto.idParalelo,
                    txtDireccion = dto.txtDireccion,
                    Longitud = dto.Longitud,
                    Latitud = dto.Latitud,
                    fcFechaIngreso = dto.fcFechaIngreso,
                    txtUsuarioIngreso = dto.txtUsuarioIngreso,
                    txtEstado = dto.txtEstado
                };

                _context.Alumnos.Add(alumno);
                await _context.SaveChangesAsync(); // 🔥 Aquí se genera idAlumno

                // 🔥 Guardar foto usando el ID generado
                if (FotoArchivo != null)
                {
                    var extension = Path.GetExtension(FotoArchivo.FileName);
                    var nombreArchivo = $"{alumno.idAlumno}{extension}";

                    var rutaCarpeta = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot/fotos"
                    );

                    if (!Directory.Exists(rutaCarpeta))
                        Directory.CreateDirectory(rutaCarpeta);

                    var rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);

                    using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                    {
                        await FotoArchivo.CopyToAsync(stream);
                    }

                    alumno.txtFoto = nombreArchivo;
                    await _context.SaveChangesAsync();
                }

                return new ServiceResult
                {
                    Success = true,
                    Message = $"Alumno creado correctamente. ID: {alumno.idAlumno}"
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
        public async Task<bool> Editar(int id, AlumnoDto dto, IFormFile? FotoArchivo)
        {
            try
            {
            
                var alumno = await _context.Alumnos.FirstOrDefaultAsync(a => a.idAlumno == id);
                if (alumno == null)
                    return false;

                // 2️⃣ Actualizar campos básicos
                alumno.txtIdentificacion = dto.txtIdentificacion;
                alumno.txtNombre = dto.txtNombre;
                alumno.txtApellidos = dto.txtApellidos;
                alumno.idInstitucion = dto.idInstitucion;
                alumno.idRepresentante = dto.idRepresentante;
                alumno.idCurso = dto.idCurso;
                alumno.idParalelo = dto.idParalelo;
                alumno.txtDireccion = dto.txtDireccion;
                alumno.Latitud = dto.Latitud;   // decimal
                alumno.Longitud = dto.Longitud; // decimal
                alumno.fcFechaModifica = dto.fcFechaModifica;
                alumno.txtUsuarioModifica = dto.txtUsuarioModifica;
                alumno.txtEstado = dto.txtEstado;

                // 3️⃣ Actualizar foto si se envía un archivo nuevo
                if (FotoArchivo != null)
                {
                    var extension = Path.GetExtension(FotoArchivo.FileName);
                    var nombreArchivo = $"{alumno.idAlumno}{extension}";

                    var rutaCarpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/fotos");
                    if (!Directory.Exists(rutaCarpeta))
                        Directory.CreateDirectory(rutaCarpeta);

                    var rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);

                    using var stream = new FileStream(rutaCompleta, FileMode.Create);
                    await FotoArchivo.CopyToAsync(stream);

                    alumno.txtFoto = nombreArchivo;
                }
                else if (!string.IsNullOrEmpty(dto.txtFoto))
                {
                    // Mantener la foto existente si no se sube archivo
                    alumno.txtFoto = dto.txtFoto;
                }

                // 4️⃣ Guardar cambios
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                // 🔹 Log completo de error e inner exceptions
                Console.WriteLine("Error principal: " + ex.Message);

                var inner = ex.InnerException;
                while (inner != null)
                {
                    Console.WriteLine("Detalle interno: " + inner.Message);
                    inner = inner.InnerException;
                }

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
                var info = await _context.Alumnos
               .FirstOrDefaultAsync(x => x.idAlumno == id);


                if (info == null)
                    return false;

                _context.Alumnos.Remove(info);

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