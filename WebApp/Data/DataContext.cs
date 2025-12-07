using WebApp.Models;

namespace WebApp.Data
{
    public class DataContext
    {
        public List<EventItem> Events { get; set; } = new();

        public List<Participant> Participants { get; set; } = new();

        public DataContext()
        {
            Participants.AddRange(new List<Participant>
            {
                new Participant { Id = 1, FullName = "Alice", Email = "alice@mail.com" },
                new Participant { Id = 2, FullName = "Bob", Email = "bob@mail.com" }
            });

            Events.AddRange(new List<EventItem>
            {
                new EventItem
                {
                    Id = 1,
                    Title = "React Workshop",
                    Date = DateTime.Now.AddDays(2),
                    Description = "Learn React basics",
                    Participants = new List<Participant> { Participants[0], Participants[1] }
                },
                new EventItem
                {
                    Id = 2,
                    Title = "Angular Bootcamp",
                    Date = DateTime.Now.AddDays(5),
                    Description = "Angular advanced topics",
                    Participants = new List<Participant>()
                }
            });
        }
    }
}
