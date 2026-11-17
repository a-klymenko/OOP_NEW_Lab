namespace Alva.Workshop;

public class Customer
{
    public string Name { get; set; } = string.Empty;
    public string Contact { get; set; } = string.Empty;

    public Customer(string name, string contact) => throw new NotImplementedException();
    public Item BringForRepair(string name, int level, string description)
        => throw new NotImplementedException();
    public Item BringForSale(string name, int level, string description)
        => throw new NotImplementedException();
    public bool Buy(Item item) => throw new NotImplementedException();
}
