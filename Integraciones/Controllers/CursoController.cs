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
    public class CursoController : ControllerBase
    {
        private readonly ICursoSevice _cursoSevice;

        public CursoController(ICursoSevice cursoSevice)
        {
            _cursoSevice = cursoSevice;
        }

        // GET: api/Aseguradoras/Combo
        [HttpGet("ComboCurso")]
        public async Task<ActionResult<List<CursoComboDto>>> GetAllForCombo()
        {
            try
            {
                var items = await _cursoSevice.GetAllForComboAsync();
                return Ok(items);
            }
            catch (Exception ex)
            {
                // Aquí puedes loguear el error si tienes un logger
                return StatusCode(500, "Ocurrió un error al obtener las aseguradoras: " + ex.Message);
            }
        }

        [HttpGet("ListaCurso")]
        public async Task<ActionResult<PagedResult<CursoComboDto>>> GetAll(int page = 1, int pageSize = 10)
        {
            var result = await _cursoSevice.GetAllPagedAsync(page, pageSize);
            return Ok(result);
        }


        /// <summary>Obtiene una identificación por ID.</summary>
        [HttpGet("ConsultId/{id}")]
        public async Task<ActionResult<CursoComboDto>> GetById(int id)
        {

            //return Ok(infoidentificacion);

            try
            {
                var info = await _cursoSevice.GetByIDAsync(id);

                if (info == null)
                    return BadRequest(new ErrorDto { Codigo = 404, Mensaje = "Curso no encontrado" });


                return Ok(info);
            }
            catch (Exception ex)
            {

                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }


        }

        /// <summary>Crea una nueva Ramo.</summary>
        [HttpPost("CrearCurso")]
        public async Task<ActionResult> Create([FromBody] CursoDto Dto)
        {

            var result = await _cursoSevice.AddAsync(Dto);

            if (!result.Success)
            {
                // Devuelve 400 BadRequest con el mensaje que venga del servicio (por ejemplo, duplicado)
                return BadRequest(new ErrorDto
                {
                    Codigo = 400,
                    Mensaje = result.Message
                });
            }

            // Devuelve 201 Created si todo fue bien
            return CreatedAtAction(
                nameof(GetById),
                new { id = Dto.idCurso},
                new ErrorDto
                {
                    Codigo = 201,
                    Mensaje = " Curso  creado exitosamente."
                }
            );


        }

  

        /// <summary>Actualiza una Identificacion existente.</summary>
        [HttpPut("Actualiza/{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] CursoDto Dto)
        {
            var result = await _cursoSevice.UpdateAsync(id, Dto);
            if (!result)
                return NotFound(new ErrorDto { Codigo = 404, Mensaje = " Curso no encontrado para Actualizar.." });
                                                               
            return Ok(new ErrorDto { Codigo = 200, Mensaje = " Curso actualizado correctamente.." });
            
        }

        /// <summary>Elimina una Identificacion por ID.</summary>
        [HttpDelete("Elimina/{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            //var result = await _identificacionService.DeleteAsync(id);
            var result = await _cursoSevice.DeleteAsync(id);
            if (!result)
                return NotFound(new ErrorDto { Codigo = 404, Mensaje = " Curso no encontrado para eliminar.." });

            return Ok(new ErrorDto { Codigo = 200, Mensaje = " Curso elminado correctamente.." });
        }
    }
}
