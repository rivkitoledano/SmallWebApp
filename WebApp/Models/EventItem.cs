namespace WebApp.Models
{
    public class EventItem
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public string? Description { get; set; }

        public List<Participant> Participants { get; set; } = new();

        static private int Counter { get; set; }

        public EventItem()
        {
            this.Id = Counter++;
        }
    }
}
