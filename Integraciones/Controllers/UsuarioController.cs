using Integraciones.Application.DTOs;
using Integraciones.Application.Interfaces;
using Integraciones.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Integraciones.Application.DTOs.EstadoComboDto;


namespace Integraciones.Controllers
{

    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioSevice _usuarioSevice;

        public UsuarioController(IUsuarioSevice aseguradoraSevice)
        {
            _usuarioSevice = aseguradoraSevice;
        }

 
        [HttpGet("RolesUsuarios")]
        public async Task<ActionResult<List<RolComboDto>>> GetAllForComboRoles()
        {
            try
            {
                var items = await _usuarioSevice.GetAllForComboRolesAsync();
                return Ok(items);
            }
            catch (Exception ex)
            {
                // Aquí puedes loguear el error si tienes un logger
                return StatusCode(500, "Ocurrió un error al obtener los Roles: " + ex.Message);
            }
        }

        [HttpGet("ComboUsuariRoles/{rolCodigo}")]
        public async Task<ActionResult<List<UsuarioComboDto>>> GetAllForComboUsuariRoles(string rolCodigo)
        {
            try
            {
                var items = await _usuarioSevice.GetUsersByRolCodigoAsync(rolCodigo);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Ocurrió un error al obtener los usuarios: " + ex.Message);
            }
        }
        // GET: api/Aseguradoras/Combo
        [HttpGet("EstadosUsuarios")]
        public async Task<ActionResult<List<RolComboDto>>> GetAllForComboEstados()
        {
            try
            {
                var items = await _usuarioSevice.GetAllForComboEstadosAsync();
                return Ok(items);
            }
            catch (Exception ex)
            {
                // Aquí puedes loguear el error si tienes un logger
                return StatusCode(500, "Ocurrió un error al obtener los Roles: " + ex.Message);
            }
        }

        [HttpGet("ListaUsuarios")]
        public async Task<ActionResult<PagedResult<UsuarioDto>>> GetAll(int page = 1, int pageSize = 10)
        {
            var result = await _usuarioSevice.GetAllPagedAsync(page, pageSize);
            return Ok(result);
        }


        /// <summary>Obtiene una identificación por ID.</summary>
        [HttpGet("ConsultId/{id}")]
        public async Task<ActionResult<UsuarioDto>> GetById(int id)
        {

            //return Ok(infoidentificacion);

            try
            {
                var info = await _usuarioSevice.GetByIDAsync(id);

                if (info == null)
                    return BadRequest(new ErrorDto { Codigo = 404, Mensaje = "Usuario no encontrado" });


                return Ok(info);
            }
            catch (Exception ex)
            {

                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }


        }

        /// <summary>Crea una nueva Aseguradora.</summary>
        [HttpPost("CrearUsuario")]
        public async Task<ActionResult> Create([FromBody] UsuarioDto Dto)
        {

            var result = await _usuarioSevice.AddAsync(Dto);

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
                new { id = Dto.idUsuario},
                new ErrorDto
                {
                    Codigo = 201,
                    Mensaje = "Usuario creado exitosamente."
                }
            );

         


        }

  

        /// <summary>Actualiza una Identificacion existente.</summary>
        [HttpPut("ActualizaUsuario/{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] UsuarioDto Dto)
        {
            var result = await _usuarioSevice.UpdateAsync(id, Dto);
            if (!result)
                return NotFound(new ErrorDto { Codigo = 404, Mensaje = "Usuario no encontrado para Actualizar.." });
                                                               
            return Ok(new ErrorDto { Codigo = 200, Mensaje = "Usuario actualizado correctamente.." });
            
        }

       
    }
}
