namespace Alva.Workshop;

public sealed class Customer
{
    public string Name { get; }
    public string Contact { get; }
    public Customer(string name, string contact)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Ім'я обов'язкове", nameof(name));
        Name = name.Trim(); Contact = contact ?? string.Empty;
    }
    public Item BringForRepair(string name, int level, string description) =>
        new(name, level, description, ItemPurpose.CustomerRepair, this);
    public Item BringForSale(string name, int level, string description) =>
        new(name, level, description, ItemPurpose.ConsignmentSale, this);
    public bool Buy(Item item)
    {
        if (item is null || item.Status != ItemStatus.ForSale) return false;
        item.Status = ItemStatus.Sold;
        return true;
    }
}
