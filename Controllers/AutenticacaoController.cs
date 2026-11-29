using ApiGestaoProcessos.Data;
using ApiGestaoProcessos.Dtos;
using ApiGestaoProcessos.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ApiGestaoProcessos.Controllers
{
    [Route("auth")]
    [ApiController]
    public class AutenticacaoController(
        AppDbContext _context,
        IConfiguration _config) : ControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
             try
            {
                var usuario = await _context.Usuarios.FirstOrDefaultAsync(x => x.Email.Equals(dto.Email));

                if (usuario is null)
                {
                    return Unauthorized(new { Mensagem = "E-mail ou senha inválidos"});
                }


                var issuer = _config["Jwt:Issuer"];
                var audience = _config["Jwt:Audience"];
                var key = _config["Jwt:Key"];

                var expiresAt = DateTimeOffset.UtcNow.AddMinutes(5);
                var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key ?? string.Empty));
                var credentials = new SigningCredentials(
                    signingKey,
                    SecurityAlgorithms.HmacSha256
                );

                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                    new Claim(JwtRegisteredClaimNames.Name, usuario.Nome),
                    new Claim(JwtRegisteredClaimNames.Email, usuario.Email)
                };

                var jwt = new JwtSecurityToken(
                    issuer: issuer,
                    audience: audience,
                    claims: claims,
                    expires: expiresAt.UtcDateTime,
                    signingCredentials: credentials
                );

                var token = new JwtSecurityTokenHandler().WriteToken(jwt);

                return Ok(new { accessToken = token, tokenType = "Bearer", expiresAt });
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }
    }
}