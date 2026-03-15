using Integraciones.Application.DTOs;
using Integraciones.Application.Interfaces;
using Integraciones.Application.Services;
using Integraciones.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Integraciones.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // 🔒 Protege todo el controlador
    public class CarreraController : ControllerBase
    {
        private readonly ICarreraService _service;

        public CarreraController(ICarreraService service)
        {
            _service = service;
        }

        // =========================
        // LISTAR TODO
        // =========================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.ObtenerTodas();
            return Ok(result);
        }

        // =========================
        // LISTAR PAGINADO
        // =========================

        [HttpGet("Listar")]
        public async Task<IActionResult> GetPaged(int page = 1, int pageSize = 10)
        {
            var result = await _service.GetAllPagedAsync(page, pageSize);
            return Ok(result);
        }

        // =========================
        // OBTENER POR ID
        // =========================
        [HttpGet("ConsultId/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.ObtenerPorId(id);

            if (result == null)
                return NotFound("Carrera no encontrada");

            return Ok(result);
        }

        // =========================
        // CREAR
        // =========================
        [HttpPost("Crear")]
        public async Task<IActionResult> Create([FromBody] CabeceraCarreraDto dto)
        {
            var result = await _service.Crear(dto);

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
                new { id = dto.idCarrera},
                new ErrorDto
                {
                    Codigo = 201,
                    Mensaje = " Carrera  creada exitosamente."
                }
            );
        }

        // =========================
        // EDITAR
        // =========================
        [HttpPut("Actualizar/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CabeceraCarreraDto dto)
        {
    
            var result = await _service.Editar(id, dto);
            if (!result)
                return NotFound(new ErrorDto { Codigo = 404, Mensaje = " Carrera no encontrada para Actualizar.." });

            return Ok(new ErrorDto { Codigo = 200, Mensaje = " Carrera actualizada correctamente.." });

        }

        // =========================
        // ELIMINAR
        [HttpPut("Eliminar/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.Eliminar(id);

            if (!result)
                return NotFound("Carrera no encontrada");

            return Ok("Carrera eliminada correctamente");
        }
    }
}