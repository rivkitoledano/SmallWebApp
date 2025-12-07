namespace WebApp.DTOs
{
    public class CreateParticipantRequest
    {
        public string FullName { get; set; } = string.Empty;

        public string? Email { get; set; }
    }
}
