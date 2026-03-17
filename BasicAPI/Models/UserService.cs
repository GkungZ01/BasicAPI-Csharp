using BasicAPI.Data;

namespace BasicAPI.Models
{
    public class UserService
    {
        public static List<UserEntity> GetAll(AppDbContext db)
        {
            List<UserEntity> users = db.users.ToList();
            return users;
        }
    }
}
