using BankManagement.DTOs;

namespace BankManagement.IServices
{
    public interface IAuthService
    {
        Task<string> Loginasync(LoginDto loginDto);
        Task<string> Registerasync(RegisterDto registerDto);
        Task<string>jwtresponceAsync(JwtResponseDto jwtresponceDto);
    }
}
