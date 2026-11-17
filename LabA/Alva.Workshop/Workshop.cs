namespace Alva.Workshop;

// Центральний клас. Три списки пов'язаних сутностей + власні записи прийомів.
public class Workshop
{
    public string Name { get; } = "Майстерня Альва";
    public string Address { get; } = string.Empty;
    public Master Master { get; } = null!; // агрегація

    private readonly List<Apprentice> _apprentices = new();
    private readonly List<Customer> _customers = new();
    private readonly List<Item> _items = new();
    private readonly List<Appointment> _appointments = new(); // композиція

    public IReadOnlyList<Apprentice> Apprentices => _apprentices.AsReadOnly();
    public IReadOnlyList<Customer> Customers => _customers.AsReadOnly();
    public IReadOnlyList<Item> Items => _items.AsReadOnly();
    public IReadOnlyList<Appointment> Appointments => _appointments.AsReadOnly();

    public Workshop(string address, Master master) => throw new NotImplementedException();
    public void AddApprentice(Apprentice apprentice) => throw new NotImplementedException();
    public void RegisterCustomer(Customer customer) => throw new NotImplementedException();
    public void ReceiveItem(Item item) => throw new NotImplementedException();
    public IReadOnlyList<Item> FindItemsForResale() => throw new NotImplementedException();
    public Appointment ScheduleDiscussion(Customer customer, Item item, DateTime when)
        => throw new NotImplementedException();
    public bool AssignRepair(Item item, IRepairer repairer) => throw new NotImplementedException();
    public bool SellItem(Item item, Customer buyer) => throw new NotImplementedException();
}
