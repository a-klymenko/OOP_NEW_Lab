namespace Alva.Workshop;

// Одна колекція речей; призначення та стан визначаються переліченнями.
public class Item
{
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; } // 1–5
    public string Description { get; set; } = string.Empty;
    public Customer? SourceCustomer { get; set; } // асоціація: клієнт існує незалежно
    public ItemPurpose Purpose { get; set; }
    public ItemStatus Status { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal RepairCost { get; set; }
    public decimal FinalPrice { get; set; }
    public bool NeedsMasterAssessment { get; set; }

    public Item(string name, int level, string description, ItemPurpose purpose,
        Customer? sourceCustomer = null)
    {
        // Lab 8: каркас за TDD, реалізацію додамо в наступній роботі.
        throw new NotImplementedException();
    }

    public decimal CalculateFinalPrice() => throw new NotImplementedException();
}
