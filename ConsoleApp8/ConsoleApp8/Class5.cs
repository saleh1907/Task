using System;

namespace ConsoleApp1
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public User(int id, string name, string email)
        {
            Id = id;
            Name = name;
            Email = email;
        }
    }
    public class AppDbContext
    {
        private User[] users;
        public User[] Users { get { return users; } }

        public AppDbContext()
        {
            users = new User[10];
            users[0] = new User(1, "Saleh", "salehtagiyev707@gmail.com");
            users[1] = new User(2, "Asraf", "asrafaghayevl@gmail.com");
            users[2] = new User(3, "Ferid", "feridmemmedov@gmail.com");
            users[3] = new User(4, "Umid", "umidalizade@gmail.com");
            users[4] = new User(5, "Nihad", "elizadenihad@gmail.com");
        }
    }
    public class UserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public User[] GetAll()
        {
            return _context.Users;
        }
        public User GetById(int id)
        {
            for (int i = 0; i < _context.Users.Length; i++)
            {
                if (_context.Users[i] != null && _context.Users[i].Id == id)
                    return _context.Users[i];
            }
            return null;
        }

        public void Create(User user)
        {
            for (int i = 0; i < _context.Users.Length; i++)
            {
                if (_context.Users[i] != null && _context.Users[i].Id == user.Id)
                {
                    Console.WriteLine(" Bu ID ile istifadeci artıq movcuddur");
                    return;
                }
            }
            for (int i = 0; i < _context.Users.Length; i++)
            {
                if (_context.Users[i] == null)
                {
                    _context.Users[i] = user;
                    Console.WriteLine(" Yeni istifadeci elave olundu");
                    return;
                }
            }
            Console.WriteLine("  Yer yoxdur, istifadəci elave edile bilmedi");
        }

        public void Delete(int id)
        {
            for (int i = 0; i < _context.Users.Length; i++)
            {
                if (_context.Users[i] != null && _context.Users[i].Id == id)
                {
                    _context.Users[i] = null;
                    Console.WriteLine($"  {id}- istifadeci silindi");
                    return;
                }
            }

            Console.WriteLine(" Bu ID ilə istifadeci tapılmadı");
        }
    }
}


   