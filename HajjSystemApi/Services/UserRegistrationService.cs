using HajjSystemApi.Model;
using HajjSystemApi.Repositories;

namespace HajjSystemApi.Services
{
    public class UserRegistrationService
    {
        private readonly IUserRegistrationRepository _repository;

        public UserRegistrationService(IUserRegistrationRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<UserRegistration>> GetAllUsersAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<UserRegistration> GetUserByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<UserRegistration> CreateUserAsync(UserRegistration userRegistration)
        {
            return await _repository.SaveAsync(userRegistration);
        }

        public async Task<UserRegistration> UpdateUserAsync(UserRegistration userRegistration)
        {
            return await _repository.UpdateAsync(userRegistration);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
