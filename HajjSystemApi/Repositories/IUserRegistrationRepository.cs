using HajjSystemApi.Model;

namespace HajjSystemApi.Repositories
{
    public interface IUserRegistrationRepository
    {
        Task<IEnumerable<UserRegistration>> GetAllAsync();
        Task<UserRegistration> GetByIdAsync(int id);
        Task<UserRegistration> SaveAsync(UserRegistration userRegistration);
        Task<UserRegistration> UpdateAsync(UserRegistration userRegistration);
        Task<bool> DeleteAsync(int id);
    }
}
 