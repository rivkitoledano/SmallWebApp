using WebApp.DTOs;
using WebApp.Models;
using WebApp.Repositories;

namespace WebApp.Services
{
    public class ParticipantsService :IParticipantsService
    {
        private readonly IParticipantsRepository _repo;

        public ParticipantsService(IParticipantsRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<ParticipantResponse>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(x => new ParticipantResponse
            {
                Id = x.Id,
                FullName = x.FullName
            }).ToList();
        }

        public async Task<ParticipantResponse> CreateAsync(CreateParticipantRequest dto)
        {
            var participant = new Participant
            {
                FullName = dto.FullName,
            };

            var created = await _repo.AddAsync(participant);

            return new ParticipantResponse
            {
                Id = created.Id,
                FullName = created.FullName,
            };
        }
    }
}
