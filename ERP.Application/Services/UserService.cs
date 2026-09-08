using ERP.Application.Interfaces;
using ERP.Domain.Entities.UserManagement;
using ERP.Domain.Interfaces;

namespace ERP.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    public UserService(IUserRepository userRepository) => _userRepository = userRepository;
    public async Task<ApplicationUser?> GetByIdAsync(Guid id) => await _userRepository.GetByIdAsync(id);
    public async Task<IReadOnlyList<ApplicationUser>> GetAllAsync() => await _userRepository.GetAllAsync();
    public async Task<ApplicationUser> CreateAsync(ApplicationUser user) => await _userRepository.AddAsync(user);
    public async Task UpdateAsync(ApplicationUser user) => await _userRepository.UpdateAsync(user);
    public async Task DeleteAsync(Guid id) => await _userRepository.DeleteAsync(id);
    public async Task<ApplicationUser?> GetByEmailAsync(string email) => await _userRepository.GetByEmailAsync(email);
    public async Task<bool> EmailExistsAsync(string email) => await _userRepository.EmailExistsAsync(email);
}
