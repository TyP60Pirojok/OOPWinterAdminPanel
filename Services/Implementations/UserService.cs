using AutoMapper;
using Data;
using Microsoft.Extensions.Logging;
using Repositories.Interfaces;
using Services.DTOs;
using Services.Helpers;
using Services.Interfaces;

namespace Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<UserService> _logger;
        private readonly IJwtService _jwtService;

        public UserService(IUserRepository repository, IMapper mapper, ILogger<UserService> logger, IJwtService jwtService)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
            _jwtService = jwtService;
        }

        public async Task<UserResponseDto> GetByIdAsync(int id)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null) return null;
            return _mapper.Map<UserResponseDto>(user);
        }

        public async Task<List<UserResponseDto>> GetAllAsync()
        {
            var users = await _repository.GetAllAsync();
            return _mapper.Map<List<UserResponseDto>>(users);
        }

        public async Task<UserResponseDto> CreateAsync(UserDto dto)
        {
            _logger.LogInformation("Create user {Username}", dto.Username);

            var existing = await _repository.GetByUsernameAsync(dto.Username);
            if (existing != null)
                throw new InvalidOperationException("User already exists");

            var user = new User
            {
                Username = dto.Username,
                PasswordHash = PasswordHelper.Hash(dto.Password),
                Role = dto.Role
            };

            await _repository.AddAsync(user);
            return _mapper.Map<UserResponseDto>(user);
        }

        public async Task<UserResponseDto> UpdateAsync(int id, UserDto dto)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null) return null;

            user.Username = dto.Username;
            if (!string.IsNullOrEmpty(dto.Password))
                user.PasswordHash = PasswordHelper.Hash(dto.Password);
            user.Role = dto.Role;

            await _repository.UpdateAsync(user);
            return _mapper.Map<UserResponseDto>(user);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null) return false;
            await _repository.DeleteAsync(user);
            return true;
        }

        public async Task<string> LoginAsync(LoginDto dto)
        {
            var user = await _repository.GetByUsernameAsync(dto.Username);
            if (user == null) return null;
            if (!PasswordHelper.Verify(dto.Password, user.PasswordHash)) return null;

            return _jwtService.GenerateToken(user.Id, user.Username, user.Role);
        }
    }
}