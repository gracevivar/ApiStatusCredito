namespace ApiStatusCredit.Dtos
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;  
        public DateTime Expire { get; set; }  

    }
}
