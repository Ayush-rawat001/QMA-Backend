namespace QuantityMeasurementAppModelLayer.DTOs
{
    public class GoogleAuthDTO
    {
        public string? IdToken { get; set; }
    }

    public class RegisterDTO
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
    }

    public class AuthResponseDTO
    {
        public string? Token { get; set; }
        public string? Username { get; set; }
        public int UserId { get; set; }
        public string? Email { get; set; }
    }
}
