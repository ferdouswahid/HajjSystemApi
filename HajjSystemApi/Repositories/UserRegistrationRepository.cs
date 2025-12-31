using System.Collections;
using HajjSystemApi.Data;
using HajjSystemApi.Model;
using Microsoft.EntityFrameworkCore;

namespace HajjSystemApi.Repositories
{
    public class UserRegistrationRepository : IUserRegistrationRepository
    {
        private readonly HajjSyestemDbContext _dbContext;

        public UserRegistrationRepository(HajjSyestemDbContext dbContext)
        {
            _dbContext = dbContext;
        }
         
        public async Task<IEnumerable<UserRegistration>> GetAllAsync()
        {
            return await _dbContext.UserRegistration.ToListAsync();
        }
        public async Task<UserRegistration> GetByIdAsync(int id)
        {
            return await _dbContext.UserRegistration.FindAsync(id);
        }

        public async Task<UserRegistration> SaveAsync(UserRegistration userRegistration)
        {
            _dbContext.UserRegistration.Add(userRegistration);
            await _dbContext.SaveChangesAsync();
            return userRegistration;
        }

        public async Task<UserRegistration> UpdateAsync(UserRegistration userRegistration)
        {
            _dbContext.Entry(userRegistration).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();
            return userRegistration;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var userRegistration = await _dbContext.UserRegistration.FindAsync(id);
            if (userRegistration == null)
            {
                return false;
            }

            _dbContext.UserRegistration.Remove(userRegistration);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
