using Microsoft.Extensions.Logging;
using WebApp.Models;

namespace WebApp.Repositories
{
    public interface IEventsRepository
    {
        Task<List<EventItem>> GetAllAsync();
        Task<EventItem?> GetByIdAsync(int id);
        Task<EventItem> AddAsync(EventItem ev);
        Task<bool> DeleteAsync(int id);
    }
}
