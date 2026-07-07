using Microsoft.EntityFrameworkCore;
namespace BankManagement.Models
{
    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public ICollection<User>? Users {  get; set; }
    }
}
