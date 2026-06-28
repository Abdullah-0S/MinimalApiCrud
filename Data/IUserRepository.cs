using UserAuth.models;

namespace UserAuth.Data
{
    public interface IUserRepository
    {
        public Task<IEnumerable<User>> GetAll();
        public Task<User?> GetById(int id);
        public Task Add(User user);
        public Task Update(User user);
        public Task Remove(User user);
        public Task<bool> isNotUniqueUsername(string username);
        public Task<int> NewUserId();
    }
}