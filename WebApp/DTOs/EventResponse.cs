namespace WebApp.DTOs
{
    public class EventResponse
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public string? Description { get; set; }

        public List<ParticipantResponse> Participants { get; set; } = new();
    }
}
