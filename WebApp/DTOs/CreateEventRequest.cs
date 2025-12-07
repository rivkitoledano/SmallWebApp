namespace WebApp.DTOs
{
    public class CreateEventRequest
    {
        public string Title { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public string? Description { get; set; }

        // אפשר להוסיף אירועים עם משתתפים ישר
        public List<CreateParticipantRequest> Participants { get; set; } = new();
    }
}
