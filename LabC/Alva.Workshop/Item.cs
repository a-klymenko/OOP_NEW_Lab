namespace Alva.Workshop;

// .NET-інтерфейси: порівняння речей і створення незалежної копії.
public class Item : IComparable<Item>, ICloneable
{
    private int _level;
    public string Name { get; set; }
    public int Level { get => _level; set { if (value is < 1 or > 5) throw new ArgumentOutOfRangeException(nameof(Level)); _level = value; } }
    public string Description { get; set; }
    public Customer? SourceCustomer { get; set; }
    public ItemPurpose Purpose { get; set; }
    public ItemStatus Status { get; set; } = ItemStatus.Received;
    public decimal PurchasePrice { get; set; }
    public decimal RepairCost { get; set; }
    public decimal FinalPrice { get; set; }
    public bool NeedsMasterAssessment { get; set; }
    public Item(string name, int level, string description, ItemPurpose purpose, Customer? sourceCustomer = null)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Назва обов'язкова", nameof(name));
        Name = name.Trim(); Level = level; Description = description ?? string.Empty;
        Purpose = purpose; SourceCustomer = sourceCustomer;
    }
    public decimal CalculateFinalPrice()
    {
        FinalPrice = PurchasePrice + RepairCost;
        return FinalPrice;
    }
    // Спершу складність, за рівності — алфавітне ім'я.
    public int CompareTo(Item? other) => other is null ? 1 :
        Level != other.Level ? Level.CompareTo(other.Level) : string.Compare(Name, other.Name, StringComparison.OrdinalIgnoreCase);
    public object Clone() => MemberwiseClone();
    public override string ToString() => $"{Name} (рівень {Level}, {Purpose}, {Status})";
}
