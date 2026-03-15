using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Integraciones.Application.DTOs;
using Integraciones.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Integraciones.Application.Services;
using Integraciones.Domain.Entities;


namespace Integraciones.Controllers
{

    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AlumnoController : ControllerBase
    {
        private readonly IAlumnosSevice _alumnoSevice;

        public AlumnoController(IAlumnosSevice alumnoSevice)
        {
            _alumnoSevice = alumnoSevice;
        }

    

        [HttpGet("Listar")]
        public async Task<ActionResult<PagedResult<AlumnoDto>>> GetAll(int page = 1, int pageSize = 10)
        {
            var result = await _alumnoSevice.GetAllPagedAsync(page, pageSize);
            return Ok(result);
        }


        /// <summary>Obtiene una identificación por ID.</summary>
        [HttpGet("ConsultId/{id}")]
        public async Task<ActionResult<AlumnoDto>> GetById(int id)
        {

            //return Ok(infoidentificacion);

            try
            {
                var info = await _alumnoSevice.ObtenerPorId(id);

                if (info == null)
                    return BadRequest(new ErrorDto { Codigo = 404, Mensaje = "Alumno no encontrado" });


                return Ok(info);
            }
            catch (Exception ex)
            {

                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }


        }

        /// <summary>Obtiene una identificación por ID.</summary>
        [HttpGet("ConsultPorInstitucion/{id}")]
        public async Task<ActionResult<AlumnoRutaSelectDto>> GetPorInstitucion(int id)
        {

            //return Ok(infoidentificacion);

            try
            {
                var info = await _alumnoSevice.ObtenerPorInstitucion(id);

                if (info == null)
                    return BadRequest(new ErrorDto { Codigo = 404, Mensaje = "Alumno no encontrado" });


                return Ok(info);
            }
            catch (Exception ex)
            {

                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }


        }

        [HttpPost("Crear")]
        public async Task<ActionResult> Create([FromForm] AlumnoDto dto,IFormFile? FotoArchivo)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // 🔹 Validar tipo imagen
                if (FotoArchivo != null && FotoArchivo.Length > 0)
                {
                    var extension = Path.GetExtension(FotoArchivo.FileName).ToLower();
                    var permitidas = new[] { ".jpg", ".jpeg", ".png" };

                    if (!permitidas.Contains(extension))
                    {
                        return BadRequest(new ErrorDto
                        {
                            Codigo = 400,
                            Mensaje = "Solo se permiten imágenes JPG o PNG."
                        });
                    }
                }

                var result = await _alumnoSevice.Crear(dto, FotoArchivo);

                if (!result.Success)
                {
                    return BadRequest(new ErrorDto
                    {
                        Codigo = 400,
                        Mensaje = result.Message
                    });
                }

                return Ok(new ErrorDto
                {
                    Codigo = 201,
                    Mensaje = result.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ErrorDto
                {
                    Codigo = 500,
                    Mensaje = "Error interno: " + ex.Message
                });
            }
        }

        /// <summary>Actualiza una Identificacion existente.</summary>
        [HttpPut("Actualiza/{id}")]
        public async Task<ActionResult> Update(int id, [FromForm] AlumnoDto Dto, IFormFile? FotoArchivo)
        {
            var result = await _alumnoSevice.Editar(id, Dto,FotoArchivo);
            if (!result)
                return NotFound(new ErrorDto { Codigo = 404, Mensaje = " Alumno no encontrado para Actualizar.." });
                                                               
            return Ok(new ErrorDto { Codigo = 200, Mensaje = " Alumno  actualizado correctamente.." });
            
        }

        /// <summary>Elimina una Identificacion por ID.</summary>
        [HttpDelete("Elimina/{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            //var result = await _identificacionService.DeleteAsync(id);
            var result = await _alumnoSevice.Eliminar(id);
            if (!result)
                return NotFound(new ErrorDto { Codigo = 404, Mensaje = " Alumno  no encontrado para eliminar.." });

            return Ok(new ErrorDto { Codigo = 200, Mensaje = " Institucion elminada correctamente.." });
        }
    }
}
