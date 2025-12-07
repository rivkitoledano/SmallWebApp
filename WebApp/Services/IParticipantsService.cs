using WebApp.DTOs;

namespace WebApp.Services
{
    public interface IParticipantsService
    {
        Task<List<ParticipantResponse>> GetAllAsync();
        Task<ParticipantResponse> CreateAsync(CreateParticipantRequest dto);
    }
}
