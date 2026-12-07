
public record Client
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
}

public record Order
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public string ProductName { get; set; } = "";
}

public sealed class CrmService
{
    private static readonly CrmService _instance = new CrmService();

    public static CrmService Instance => _instance;

    private List<Client> _clients = new List<Client>();
    private List<Order> _orders = new List<Order>();

    private CrmService()
    {
        Console.WriteLine("Экземпляр CrmService создан!");
    }


    public void AddClient(string name, string email)
    {
        int id = (_clients.Count > 0 ? _clients.Max(c => c.Id) : 0) + 1;
        _clients.Add(new Client { Id = id, Name = name, Email = email });
        Console.WriteLine($"'{name}' успешно добавлен.");
    }

    public List<Client> GetAllClients()
    {
        return _clients;
    }

    public List<Order> GetClientOrders(int clientId)
    {
        return _orders.FindAll(o => o.ClientId == clientId);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- Демонстрация работы CrmService ---");

        var service = CrmService.Instance;

        service.AddClient("ООО \"Рога и Копыта\"", "sales@horns-hooves.com");
        service.AddClient("Иван Петров", "ivan@mail.ru");

        Console.WriteLine("\nСписок всех клиентов:");
        foreach (var c in service.GetAllClients())
        {
            Console.WriteLine($"- {c.Name} ({c.Email})");
        }

        var anotherService = CrmService.Instance;
        Console.WriteLine($"\nЭто один и тот же объект? {ReferenceEquals(service, anotherService)}");

        Console.ReadKey();
    }
}


