using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RoyelVilla_Api.Data;
using RoyelVilla_Api.Models;
using RoyelVilla_Api.Models.DTO;

namespace RoyelVilla_Api.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        public AuthService(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;

        }

        public async Task<bool> IsEmailExists(string Email)
        {
            return await _db.Users.AnyAsync(u => u.Email.ToLower() == Email.ToLower());
        }

        public Task<LoginResponseDTO?> LoginAsync(LoginRequestDTO loginRequestDTO)
        {
            throw new NotImplementedException();
        }

        public async Task<UserDTO?> RegisterAsync(RegistrationRequestDTO registrationRequestDTO)
        {
            try
            {

                if (await IsEmailExists(registrationRequestDTO.Email))
                {
                    throw new InvalidOperationException($"User with {registrationRequestDTO.Email} email already exists");
                }

                User user = new()
                {
                    Email = registrationRequestDTO.Email,
                    Name = registrationRequestDTO.Name,
                    Password = registrationRequestDTO.Password,
                    Role = string.IsNullOrEmpty(registrationRequestDTO.Role) ? "customer" : registrationRequestDTO.Role,
                    CreatedDate = DateTime.UtcNow,
                };

                await _db.Users.AddAsync(user);
                await _db.SaveChangesAsync();

                return _mapper.Map<UserDTO>(user);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Unexpected error occured ${ex.Message.ToString()}");
            }

        }
    }
}
