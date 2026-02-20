using System.Threading.Tasks;

class UserService : IUserService
{
    private static User[] users = [];
    public void AddUser(User user)
    {
        Array.Resize(ref users, users.Length + 1);
        users[users.Length - 1] = user;
    }
    public void SearchByEmail(string email)
    {
        User[] foundEmail = [];

        try
        {
            foreach (var item in users)
            {
                if (item.Email == email)
                {
                    Array.Resize(ref foundEmail, foundEmail.Length + 1);
                    foundEmail[users.Length - 1] = item;
                }

            }
        }

        catch
        {
            throw new ConflictException();
        }
        
    }
}
