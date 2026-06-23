using AutoMapper;
using TestCqrs.Dtos;
using TestCqrs.Entities;
using TestCqrs.Repositories;

namespace TestCqrs.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IMapper _mapper;
        public UserService(IUserRepository repository ,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<UserDto> AddAsync(UserDto userDto)
        {
            var user = _mapper.Map<User>(userDto);
            await _repository.AddAsync(user);
            return userDto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
           return await _repository.DeleteAsync(id);

        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users =  await _repository.GetAllAsync();
            var usersDto = _mapper.Map<IEnumerable<UserDto>>(users);
            return usersDto;
        }

        public async Task<UserDto> GetByIdAsync(int id)
        {
            var user = await _repository.GetByIdAsync(id);
            return _mapper.Map<UserDto>(user);
        }

        public async Task<bool> UpdateAsync(int id, UserDto userDto)
        {
            var user  = _mapper.Map<User>(userDto);
            return await _repository.UpdateAsync(id , user);
        }
    }
}