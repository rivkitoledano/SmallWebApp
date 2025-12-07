namespace WebApp.Models
{
    public class Participant
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string? Email { get; set; }
    }
}
