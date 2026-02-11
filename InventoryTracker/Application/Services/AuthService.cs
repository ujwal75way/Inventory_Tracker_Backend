using InventoryTracker.Application.DTO;
using InventoryTracker.Application.Interfaces;
using InventoryTracker.Domain.Entities;
using InventoryTracker.Infrastructure.Services;

namespace InventoryTracker.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;

        public AuthService(IUserRepository userRepository, IJwtService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            if (await _userRepository.EmailExistsAsync(dto.Email))
                throw new Exception("Email already exists");

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = PasswordHasher.Hash(dto.Password),
                Role = dto.Role
            };

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();
            

            var token = _jwtService.GenerateToken(
                user.Id,
                user.Email,
                user.Role.ToString()
            );

            return new AuthResponseDto
            {
                Token = token,
                Role = user.Role.ToString(),
                UserId = user.Id
            };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);

            if (user == null)
                throw new Exception("Invalid credentials");

            if (user.PasswordHash != PasswordHasher.Hash(dto.Password))
                throw new Exception("Invalid credentials");

            var token = _jwtService.GenerateToken(
                user.Id,
                user.Email,
                user.Role.ToString()
            );

            return new AuthResponseDto
            {
                Token = token,
                Role = user.Role.ToString(),
                UserId = user.Id
            };
        }
    }
}
