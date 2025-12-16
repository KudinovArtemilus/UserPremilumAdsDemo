using UserPremilumAdsDemo;

internal class Program
{
    private static void Main(string[] args)
    {
        List<User> users = new List<User>
        {
            new User { Login = "user1", Name = "Иван", IsPremium = false },
            new User { Login = "user2", Name = "Мария", IsPremium = true },
            new User { Login = "user3", Name = "Петр", IsPremium = false },
            new User { Login = "user4", Name = "Анна", IsPremium = true
        }
            };
        foreach (var user in users)
        {
            Console.WriteLine($"Здравствуйте, {user.Name}!");
            if (!user.IsPremium)
            {
                ShowAds();
            }
            else
            {
                Console.WriteLine("Спасибо, что вы с нами в премиум!");
            }
        }
    }
    static void ShowAds()
    {
        Console.WriteLine("Посетите наш новый сайт с бесплатными играми ....");
        Thread.Sleep(1000);
        Console.WriteLine("Купите подписку ");
        Thread.Sleep(2000);
        Console.WriteLine("Оформите премиум");
        Thread.Sleep(3000);
    }

}