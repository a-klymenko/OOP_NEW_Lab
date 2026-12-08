using System.Collections;

namespace Alva.Workshop;

// IEnumerable<Item> дозволяє foreach по майстерні.
public sealed class Workshop : IEnumerable<Item>
{
    // Три події: одна з власним делегатом, дві зі стандартним EventHandler<T>.
    public event ItemReceivedHandler? ItemReceived;
    public event EventHandler<ItemEventArgs>? RepairCompleted;
    public event EventHandler<ItemEventArgs>? ItemSold;

    public string Name { get; } = "Майстерня Альва";
    public string Address { get; }
    public Master Master { get; }
    private readonly List<Apprentice> _apprentices = new();
    private readonly List<Customer> _customers = new();
    private readonly List<Item> _items = new();
    private readonly List<Appointment> _appointments = new();
    public IReadOnlyList<Apprentice> Apprentices => _apprentices.AsReadOnly();
    public IReadOnlyList<Customer> Customers => _customers.AsReadOnly();
    public IReadOnlyList<Item> Items => _items.AsReadOnly();
    public IReadOnlyList<Appointment> Appointments => _appointments.AsReadOnly();
    public Workshop(string address, Master master)
    {
        if (string.IsNullOrWhiteSpace(address)) throw new ArgumentException("Адреса обов'язкова", nameof(address));
        Address = address.Trim(); Master = master ?? throw new ArgumentNullException(nameof(master));
    }
    public void AddApprentice(Apprentice apprentice)
    {
        ArgumentNullException.ThrowIfNull(apprentice);
        if (!_apprentices.Contains(apprentice)) _apprentices.Add(apprentice);
    }
    public void RegisterCustomer(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);
        if (!_customers.Contains(customer)) _customers.Add(customer);
    }
    public void ReceiveItem(Item item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (_items.Contains(item)) return;
        _items.Add(item);
        if (item.SourceCustomer is not null) RegisterCustomer(item.SourceCustomer);
        item.Status = item.NeedsMasterAssessment ? ItemStatus.AwaitingAssessment : ItemStatus.AwaitingRepair;
        ItemReceived?.Invoke(this, new ItemEventArgs(item, $"Прийнято річ «{item.Name}»"));
    }
    public IReadOnlyList<Item> FindItemsForResale() => _items
        .Where(x => (x.Purpose is ItemPurpose.WorkshopResale or ItemPurpose.ConsignmentSale) && x.Status != ItemStatus.Sold)
        .ToList().AsReadOnly();
    public Appointment ScheduleDiscussion(Customer customer, Item item, DateTime when)
    {
        ArgumentNullException.ThrowIfNull(customer);
        ArgumentNullException.ThrowIfNull(item);
        RegisterCustomer(customer);
        AppointmentKind kind = item.Purpose == ItemPurpose.CustomerRepair ? AppointmentKind.RepairConsultation : AppointmentKind.SaleConsultation;
        var result = new Appointment(customer, item, when, kind, Master.GetDiscussionDuration(item.Level));
        _appointments.Add(result);
        return result;
    }
    // Поліморфізм: через IRepairer працюють і Master, і Apprentice.
    public bool AssignRepair(Item item, IRepairer repairer)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(repairer);
        if (!_items.Contains(item) || !repairer.CanRepair(item) || item.Status == ItemStatus.Sold) return false;
        item.Status = item.Purpose == ItemPurpose.CustomerRepair ? ItemStatus.ReadyForReturn : ItemStatus.ForSale;
        RepairCompleted?.Invoke(this, new ItemEventArgs(item, $"Ремонт завершено: «{item.Name}»"));
        return true;
    }
    public bool SellItem(Item item, Customer buyer)
    {
        if (item is null || buyer is null || !_items.Contains(item) || item.Purpose == ItemPurpose.CustomerRepair || item.Status == ItemStatus.Sold) return false;
        if (item.Status != ItemStatus.ForSale) item.Status = ItemStatus.ForSale; // Демонстраційна миттєва готовність
        RegisterCustomer(buyer);
        bool sold = buyer.Buy(item);
        if (sold)
            ItemSold?.Invoke(this, new ItemEventArgs(item, $"Продано «{item.Name}» покупцю {buyer.Name}"));
        return sold;
    }
    // Predicate<T> — параметр-делегат, який вирішує, чи підходить річ.
    public IReadOnlyList<Item> FindItems(Predicate<Item> condition)
    {
        ArgumentNullException.ThrowIfNull(condition);
        return _items.FindAll(condition).AsReadOnly();
    }

    // Func<T, TResult> — делегат для вибору грошової величини.
    public decimal CalculateTotal(Func<Item, decimal> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);
        return _items.Sum(selector);
    }

    // Action<T> — делегат для виконання дії над кожною річчю.
    public void ForEachItem(Action<Item> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        _items.ForEach(action);
    }

    public IEnumerator<Item> GetEnumerator() => _items.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
