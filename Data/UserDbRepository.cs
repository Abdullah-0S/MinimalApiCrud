using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using UserAuth.models;

namespace UserAuth.Data
{
    public class UserDbRepository : IUserRepository
    {
        private readonly AppDbContext _db;
        public UserDbRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<IEnumerable<User>> GetAll()
        {
             return await _db.Users.ToListAsync();
        }
        public async Task<User?> GetById(int id)
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
        }
        public async Task<bool> isNotUniqueUsername(string username)
        {
            return await _db.Users.AnyAsync(u => u.Username == username);
        }
        public async Task Add(User user)
        {
            await _db.Users.AddAsync(user);
            await _db.SaveChangesAsync();
        }
        public async Task Update(User user)
        {
            _db.Users.Update(user);
            await _db.SaveChangesAsync();
        }
        public async Task Remove(User user)
        {
            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
        }
        public async Task<bool> IsNotUniqueUsername(string username){
            return !await _db.Users.AnyAsync(u => u.Username == username);
        }
        public Task<int> NewUserId(){
            return Task.FromResult(0);
        }

    }
}