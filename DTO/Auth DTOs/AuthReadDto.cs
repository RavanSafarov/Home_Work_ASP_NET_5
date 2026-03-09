namespace Home_Work_3_ASPNET.DTO.Auth_DTOs;

public class AuthReadDto
{
    public string Email { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public DateTime ExpiredAt { get; set; }
    public IEnumerable<string> Roles { get; set; } = new List<string>();
}
