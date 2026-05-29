using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[Route("api/[controller]")]
[ApiController]
public class LoginController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public LoginController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpPost]
    public IActionResult Login([FromBody] ML.Login request)
    {
        // Aquí valida contra tu BD.
        // Ejemplo básico:
        if (request.Email != "admin@test.com" || request.Password != "123456")
        {
            return Unauthorized(new
            {
                success = false,
                message = "Usuario o contraseña incorrectos"
            });
        }

        int idUser = 1;

        string token = GenerateJwtToken(idUser, request.Email);

        int expireMinutes = Convert.ToInt32(_configuration["Jwt:ExpireMinutes"]);

        Response.Cookies.Append("jwtToken", token, new CookieOptions
        {
            HttpOnly = true, //solo se envia por peticiones https, NADIE pueda leerla
            Secure = true, // https ** ssl
            SameSite = SameSiteMode.None,
            Expires = DateTimeOffset.UtcNow.AddMinutes(expireMinutes), //mas que el token
            Path = "/"
        });

        return Ok(new
        {
            success = true,
            message = "Login correcto"
        });
    }


    [HttpPost]
    [Route("VerifyAdminstrador")]
    [Authorize(Roles = "Administrador")] //403 Forbidden
    public IActionResult VerifyTokenAdministrador()
    {
        return Ok(new
        {
            Rol = "Adminsitrador"
        });
    }

   

    private string GenerateJwtToken(int idUser, string email)
    {
        string jwtKey = _configuration["Jwt:Key"];
        string jwtIssuer = _configuration["Jwt:Issuer"];
        string jwtAudience = _configuration["Jwt:Audience"];
        int expireMinutes = Convert.ToInt32(_configuration["Jwt:ExpireMinutes"]);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, idUser.ToString()),
            new Claim(ClaimTypes.Email, email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Role, "Usuario")
        };

        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey)
        );

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expireMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
