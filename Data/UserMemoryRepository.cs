using UserAuth.models;

namespace UserAuth.Data
{
    public class UserMemoryRepository : IUserRepository 
    {
        public static List<User>? UsersList {get; set;}
        public UserMemoryRepository()
        {
            UsersList = new List<User>();
        }
        public Task<IEnumerable<User>> GetAll()
        {
            return Task.FromResult<IEnumerable<User>>(UsersList);
        }
        public Task<User?> GetById(int id)
        {
            return Task.FromResult<User?>(UsersList.FirstOrDefault(u => u.Id == id));
        }
        public Task<bool> isNotUniqueUsername(string username)
        {
            return Task.FromResult<bool>(UsersList.Any(u => u.Username == username));
        }
        public Task<int> NewUserId()
        {
            var LastUser = UsersList.LastOrDefault();
            return Task.FromResult(LastUser != null ? LastUser.Id + 1: 1);
        }
        public Task Add(User user)
        {
            UsersList.Add(user);
            return Task.CompletedTask;
        }
        public Task Update(User user)
        {
            /*
                Auto change because User list 
                has refrance to the user
            */

            return Task.CompletedTask;
        }
        public Task Remove(User user)
        {
            UsersList.Remove(user);
            return Task.CompletedTask;

        }
    }
}