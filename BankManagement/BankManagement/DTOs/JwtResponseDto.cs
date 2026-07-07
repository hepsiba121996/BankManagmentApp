namespace BankManagement.DTOs
{
    public class JwtResponseDto
    {
        public string UserName {  get; set; }
        public string Password { get; set; }
        public string Role {  get; set; }
        public string Token { get; set; }

    }
}
