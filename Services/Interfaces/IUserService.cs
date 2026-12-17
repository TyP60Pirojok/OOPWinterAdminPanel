using Services.DTOs;

namespace Services.Interfaces
{
    public interface IUserService
    {
        Task<UserResponseDto> GetByIdAsync(int id);
        Task<List<UserResponseDto>> GetAllAsync();
        Task<UserResponseDto> CreateAsync(UserDto dto);
        Task<UserResponseDto> UpdateAsync(int id, UserDto dto);
        Task<bool> DeleteAsync(int id);
        Task<string> LoginAsync(LoginDto dto);
    }
}