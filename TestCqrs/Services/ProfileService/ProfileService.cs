using AutoMapper;
using TestCqrs.Dtos;
using TestCqrs.Entities;
using TestCqrs.Repositories.ProfileRepo;

namespace TestCqrs.Services.ProfileService
{
    public class ProfileService : IProfileService
    {
        private readonly IProfileRepository _repository;
        private readonly IMapper _mapper;
        public ProfileService(IProfileRepository repository , IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        
        public async Task<ProfileDto?> AddAsync(ProfileDto profileDto)
        {
            var profileEntity = _mapper.Map<ProfileEntity>(profileDto);
            await _repository.AddAsync(profileEntity);
            return _mapper.Map<ProfileDto>(profileEntity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<ProfileDto>> GetAllAsync()
        {
            var profiles = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ProfileDto>>(profiles);
        }

        public async Task<ProfileDto?> GetByIdAsync(int id)
        {
            var profileEntity = await _repository.GetByIdAsync(id);
            return _mapper.Map<ProfileDto>(profileEntity);
        }

        public async Task<bool> UpdateAsync(int id, ProfileDto profileDto)
        {
            var profileEntity = _mapper.Map<ProfileEntity>(profileDto);
            return await _repository.UpdateAsync(id, profileEntity);
        }
    }
}