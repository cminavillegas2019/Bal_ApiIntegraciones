using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Integraciones.Application.DTOs;
using Integraciones.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Integraciones.Application.Services;


namespace Integraciones.Controllers
{

    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class InstitucionController : ControllerBase
    {
        private readonly IInstitucionSevice _institucionSevice;

        public InstitucionController(IInstitucionSevice institucionSevice)
        {
            _institucionSevice = institucionSevice;
        }

        // GET: api/Aseguradoras/Combo
        [HttpGet("ComboInstitucion")]
        public async Task<ActionResult<List<InstitucionComboDto>>> GetAllForCombo()
        {
            try
            {
                var items = await _institucionSevice.GetAllForComboAsync();
                return Ok(items);
            }
            catch (Exception ex)
            {
                // Aquí puedes loguear el error si tienes un logger
                return StatusCode(500, "Ocurrió un error al obtener las aseguradoras: " + ex.Message);
            }
        }

        [HttpGet("ListaInstitucion")]
        public async Task<ActionResult<PagedResult<InstitucionDto>>> GetAll(int page = 1, int pageSize = 10)
        {
            var result = await _institucionSevice.GetAllPagedAsync(page, pageSize);
            return Ok(result);
        }


        /// <summary>Obtiene una identificación por ID.</summary>
        [HttpGet("ConsultId/{id}")]
        public async Task<ActionResult<InstitucionDto>> GetById(int id)
        {

            //return Ok(infoidentificacion);

            try
            {
                var info = await _institucionSevice.GetByIDAsync(id);

                if (info == null)
                    return BadRequest(new ErrorDto { Codigo = 404, Mensaje = "Institución no encontrada" });


                return Ok(info);
            }
            catch (Exception ex)
            {

                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }


        }

        /// <summary>Crea una nueva Ramo.</summary>
        [HttpPost("Crear")]
        public async Task<ActionResult> Create([FromBody] InstitucionDto Dto)
        {

            var result = await _institucionSevice.AddAsync(Dto);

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
                new { id = Dto.idInstitucion},
                new ErrorDto
                {
                    Codigo = 201,
                    Mensaje = " Institucion  creada exitosamente."
                }
            );


        }

  

        /// <summary>Actualiza una Identificacion existente.</summary>
        [HttpPut("Actualiza/{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] InstitucionDto Dto)
        {
            var result = await _institucionSevice.UpdateAsync(id, Dto);
            if (!result)
                return NotFound(new ErrorDto { Codigo = 404, Mensaje = " Institucion no encontrada para Actualizar.." });
                                                               
            return Ok(new ErrorDto { Codigo = 200, Mensaje = " Institucion actualizada correctamente.." });
            
        }

        /// <summary>Elimina una Identificacion por ID.</summary>
        [HttpDelete("Elimina/{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            //var result = await _identificacionService.DeleteAsync(id);
            var result = await _institucionSevice.DeleteAsync(id);
            if (!result)
                return NotFound(new ErrorDto { Codigo = 404, Mensaje = " Institucion no encontrada para eliminar.." });

            return Ok(new ErrorDto { Codigo = 200, Mensaje = " Institucion elminada correctamente.." });
        }
    }
}
