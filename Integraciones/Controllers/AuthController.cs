using Integraciones.Application.DTOs;
using Integraciones.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Reflection.PortableExecutable;

namespace Integraciones.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IJwtTokenService _jwtTokenService;
        private readonly IConfiguration _configuration;

        public AuthController(IJwtTokenService jwtTokenService, IConfiguration configuration)
        {
            _jwtTokenService = jwtTokenService;
            _configuration = configuration;
        }

        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]

        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {


            try
            {
                var connectionString = _configuration.GetConnectionString("DefaultConnection");

                using var connection = new SqlConnection(connectionString);
                using var command = new SqlCommand("sp_ValidarAcceso", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@txtUsuario", request.Username);
                command.Parameters.AddWithValue("@Clave", request.Password);

                await connection.OpenAsync();

                using var reader = await command.ExecuteReaderAsync();

                string rol = "adm";

                if (await reader.ReadAsync())
                {
                    bool usuarioExiste = Convert.ToBoolean(reader["UsuarioExiste"]);
                    bool claveCorrecta = reader["ClaveCorrecta"] != DBNull.Value && Convert.ToBoolean(reader["ClaveCorrecta"]);
                    rol = reader["Rol"] != DBNull.Value ? reader["Rol"].ToString() : "adm";

                    if (!usuarioExiste)
                        return Unauthorized(new ErrorDto { Codigo = 404, Mensaje = "Usuario no existe" });

                    if (!claveCorrecta)
                        return Unauthorized(new ErrorDto { Codigo = 401, Mensaje = "Clave incorrecta" });
                }

                var token = _jwtTokenService.GenerateToken(request.Username);

                return Ok(new LoginResponse
                {
                    Token = token,
                    Expiracion = DateTime.UtcNow.AddHours(1),
                    Rol = rol
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message,
                    detalle = ex.InnerException?.Message
                });
            }
        }



    }



}
