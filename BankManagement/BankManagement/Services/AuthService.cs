using BankManagement.DTOs;
using BCrypt.Net;
using BankManagement.IServices;
using BankManagement.Models;
using BankManagement.MyDbcontext;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BankManagement.Services
{
    public class AuthService : IAuthService
    {
        private readonly BankDbContext _context;
        
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;

        public AuthService(
            BankDbContext context,
            IConfiguration configuration,
            IEmailService emailService)
        {
            _context = context;
            _configuration = configuration;
            _emailService = emailService;
        }

        public async Task<string> Registerasync(RegisterDto registerDto)
        {
            var existingUser = await _context.users
                .FirstOrDefaultAsync(x => x.Email == registerDto.Email);

            if (existingUser != null)
            {
                return "User already exists";
            }

            var user = new User
            {
                UserName = registerDto.UserName,
                Email = registerDto.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(
                    registerDto.Password),
                MobileNo=registerDto.Mobile,
                RoleId = registerDto.RoleId,
            };

            await _context.users.AddAsync(user);
            await _context.SaveChangesAsync();
            //Mail to user
            try
            {
                await _emailService.SendEmailAsync(
                    user.Email,
                    "Registration Successful",
                    $"Hello {user.UserName}, your account has been created successfully.");

                // Mail to admin

                await _emailService.SendEmailAsync(
                    "Hepsiba121996@gmail.com",
                    "New User Registered",
                     $"New user registered.\n\nName: {user.UserName}\nEmail: {user.Email}");

            }
            catch (Exception ex)
            {
                return ex.Message;
            }
           
            return "User Registered Successfully";
        }

        public async Task<string> Loginasync(LoginDto loginDto)
        {
            Console.WriteLine($"Received Email: '{loginDto.Email}'");

            var user = await _context.users
                        .Include(u => u.Role)
                        .FirstOrDefaultAsync(x =>
                         x.Email.Trim().ToLower() ==
                         loginDto.Email.Trim().ToLower());
            if (user == null)
            {
                return $"User not found for email: {loginDto.Email}";
            }


            bool isPasswordValid =
                BCrypt.Net.BCrypt.Verify(
                    loginDto.Password,
                    user.Password);

            if (!isPasswordValid)
            {
                return "Invalid Password";
            }

            var token = GenerateJwtToken(user);

            await _emailService.SendEmailAsync(
                user.Email,
                "Login Alert",
                $"Hello {user.UserName},<br/><br/>" +
                $"Your account was logged in successfully at " +
                $"{DateTime.Now}.<br/><br/>" +
                $"If this was not you, please contact support immediately.");

            return token;
        }

        public async Task<string> jwtresponceAsync(JwtResponseDto jwtresponceDto)
        {
            await Task.CompletedTask;

            return jwtresponceDto.Token;
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new List<Claim>
{
              new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
              new Claim(ClaimTypes.Name, user.UserName),
              new Claim(ClaimTypes.Role, user.Role.RoleName)
};

            var identity = new ClaimsIdentity(claims);

            var jwtKey = _configuration["Jwt:Key"];

            if (string.IsNullOrEmpty(jwtKey))
            {
                throw new Exception("JWT Key is missing in appsettings.json");
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey));
            var credentials =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}