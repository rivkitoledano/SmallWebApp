using WebApp.Data;
using WebApp.Models;

namespace WebApp.Repositories
{
    public class ParticipantsRepository : IParticipantsRepository
    {
        private readonly DataContext _context;
        private int _eventIdCounter = 3;
        public ParticipantsRepository(DataContext context)
        {
            _context = context;
        }
        public Task<List<Participant>> GetAllAsync()
        {
            return Task.FromResult(_context.Participants.ToList());
        }

        public Task<Participant?> GetByIdAsync(int id)
        {
            return Task.FromResult(_context.Participants.FirstOrDefault(p => p.Id == id));
        }

        public Task<Participant> AddAsync(Participant participant)
        {
            participant.Id = _eventIdCounter++;
            _context.Participants.Add(participant);
            return Task.FromResult(participant);
        }
    }
}
