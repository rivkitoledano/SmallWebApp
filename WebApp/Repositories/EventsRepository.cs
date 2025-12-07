using Microsoft.Extensions.Logging;
using WebApp.Data;
using WebApp.Models;

namespace WebApp.Repositories
{
    public class EventsRepository :IEventsRepository
    {
        private readonly DataContext _context;
        private int _eventIdCounter = 3;
        public EventsRepository(DataContext context)
        {
            _context = context;
        }

        public Task<List<EventItem>> GetAllAsync()
        {
            return Task.FromResult(_context.Events.ToList());
        }

        public Task<EventItem?> GetByIdAsync(int id)
        {
            return Task.FromResult(_context.Events.FirstOrDefault(e => e.Id == id));
        }

        public Task<EventItem> AddAsync(EventItem ev)
        {
            ev.Id = _eventIdCounter++;
            _context.Events.Add(ev);
            return Task.FromResult(ev);
        }

        public Task<bool> DeleteAsync(int id)
        {
            var ev = _context.Events.FirstOrDefault(e => e.Id == id);
            if (ev == null)
                return Task.FromResult(false);

            _context.Events.Remove(ev);
            return Task.FromResult(true);
        }
    }
}
