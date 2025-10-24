using ConsoleApp1;

internal class Program
{
    static void Main(string[] args)
    {
        AppDbContext db = new AppDbContext();
        UserService userService = new UserService(db);


        Console.WriteLine(" İstifadecilerin siyahısı:");
        ShowAll(userService);


        Random rnd = new Random();
        int newId = rnd.Next(6, 100);
        string name=Console.ReadLine();
        string email=Console.ReadLine();
        userService.Create(new User(newId, name,email));

        Console.WriteLine(" elaveden sonra siyahı:");
        ShowAll(userService);

        int x=Convert.ToInt32(Console.ReadLine());
        userService.Delete(x);
       name = Console.ReadLine();
        email = Console.ReadLine();


        Console.WriteLine(" Silinme bas verenden  sonra siyahı:");
        ShowAll(userService);


        Console.WriteLine(" ID = 2 olan istifadeci:");
        User found = userService.GetById(2);
        if (found != null)
            Console.WriteLine($"{found.Id} - {found.Name} - {found.Email}");
        else
            Console.WriteLine("İstifadəçi tapılmadı");

        Console.ReadLine();
    }

    static void ShowAll(UserService userService)
    {
        User[] allUsers = userService.GetAll();
        for (int i = 0; i < allUsers.Length; i++)
        {
            if (allUsers[i] != null)
                Console.WriteLine($"{allUsers[i].Id} - {allUsers[i].Name} - {allUsers[i].Email}");
        }
    }
}
