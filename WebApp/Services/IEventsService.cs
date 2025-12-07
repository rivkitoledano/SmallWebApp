using Microsoft.AspNetCore.Mvc.Diagnostics;
using WebApp.DTOs;

namespace WebApp.Services
{
    public interface IEventsService
    {
        Task<List<EventResponse>> GetAllAsync();
        Task<EventResponse?> GetByIdAsync(int id);
        Task<EventResponse> CreateAsync(CreateEventRequest dto);
        Task<bool> DeleteAsync(int id);
    }
}
