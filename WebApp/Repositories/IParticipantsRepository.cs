using WebApp.Models;

namespace WebApp.Repositories
{
    public interface IParticipantsRepository
    {
        Task<List<Participant>> GetAllAsync();
        Task<Participant?> GetByIdAsync(int id);
        Task<Participant> AddAsync(Participant participant);
    }
}
