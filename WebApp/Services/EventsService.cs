using WebApp.DTOs;
using WebApp.Models;
using WebApp.Repositories;

namespace WebApp.Services
{
    public class EventsService : IEventsService
    {
        private readonly IEventsRepository _eventsRepo;
        private readonly IParticipantsRepository _participantsRepo;

        // Constructor
        public EventsService(IEventsRepository eventsRepo, IParticipantsRepository participantsRepo)
        {
            _eventsRepo = eventsRepo;
            _participantsRepo = participantsRepo;
        }

        // Methods
        public async Task<List<EventResponse>> GetAllAsync()
        {
            var events = await _eventsRepo.GetAllAsync();

            return events.Select(e => new EventResponse
            {
                Id = e.Id,
                Title = e.Title,
                Date = e.Date,
                Participants = e.Participants?
                    .Select(p => new ParticipantResponse
                    {
                        Id = p.Id,
                        FullName = p.FullName,
                        Email = p.Email
                    })
                    .ToList() ?? new List<ParticipantResponse>()
            }).ToList();
        }

        public async Task<EventResponse?> GetByIdAsync(int id)
        {
            var ev = await _eventsRepo.GetByIdAsync(id);
            if (ev == null) return null;

            return new EventResponse
            {
                Id = ev.Id,
                Title = ev.Title,
                Date = ev.Date,
                Participants = ev.Participants?
                    .Select(p => new ParticipantResponse
                    {
                        Id = p.Id,
                        FullName = p.FullName,
                        Email = p.Email
                    })
                    .ToList() ?? new List<ParticipantResponse>()
            };
        }

        public async Task<EventResponse> CreateAsync(CreateEventRequest dto)
        {
            // ממפה את המשתתפים אם יש
            var participants = dto.Participants?.Select(p => new Participant
            {
                FullName = p.FullName,
                Email = p.Email
            }).ToList() ?? new List<Participant>();

            var ev = new EventItem
            {
                Title = dto.Title,
                Date = dto.Date,
                Description = dto.Description,
                Participants = participants
            };

            var created = await _eventsRepo.AddAsync(ev);

            return new EventResponse
            {
                Id = created.Id,
                Title = created.Title,
                Date = created.Date,
                Description = created.Description,
                Participants = created.Participants.Select(p => new ParticipantResponse
                {
                    Id = p.Id,
                    FullName = p.FullName,
                    Email = p.Email
                }).ToList()
            };
        }


        public Task<bool> DeleteAsync(int id)
        {
            return _eventsRepo.DeleteAsync(id);
        }
    }
}
