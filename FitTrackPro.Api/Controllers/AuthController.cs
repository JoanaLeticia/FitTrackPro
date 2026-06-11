using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FitTrackPro.Api.Data;
using FitTrackPro.Api.Models;

namespace FitTrackPro.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly FitTrackDbContext _context;
        private readonly IConfiguration _configuration;

        // Injetamos o Contexto do Banco e as Configurações (para ler a chave JWT do appsettings)
        public AuthController(FitTrackDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (usuario == null || usuario.SenhaHash != request.Senha)
            {
                return Unauthorized(new { mensagem = "E-mail ou senha incorretos." });
            }

            // Descobre o perfil do usuário consultando as tabelas filhas
            string role = "UsuarioDefault";
            if (await _context.Administradores.AnyAsync(a => a.UsuarioId == usuario.Id)) role = "Administrador";
            else if (await _context.Personais.AnyAsync(p => p.UsuarioId == usuario.Id)) role = "Personal";
            else if (await _context.Alunos.AnyAsync(a => a.UsuarioId == usuario.Id)) role = "Aluno";

            // Passamos a role encontrada para o gerador de Token
            var token = GerarJwtToken(usuario, role);

            return Ok(new
            {
                mensagem = "Login realizado com sucesso!",
                token = token,
                usuarioNome = usuario.Nome,
                perfil = role
            });
        }

        // Adicione o parâmetro 'string role' aqui
        private string GerarJwtToken(Usuario usuario, string role)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = Encoding.ASCII.GetBytes(jwtSettings["Key"]!);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim(ClaimTypes.Role, role) // <-- ESTA É A MÁGICA DA AUTORIZAÇÃO
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }

    // Classe auxiliar DTO (Data Transfer Object) para receber os dados do Front-End
    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
    }
}