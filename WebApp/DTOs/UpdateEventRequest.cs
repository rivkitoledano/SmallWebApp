namespace WebApp.DTOs
{
    public class UpdateEventRequest
    {
        public string Title { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public string? Description { get; set; }

        // אפשר להוסיף אירועים עם משתתפים ישר
        public List<UpdateEventRequest> Participants { get; set; } = new();
    }
}
