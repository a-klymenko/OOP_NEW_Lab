namespace Alva.Workshop;

// Абстрактний працівник: спільний стан і контракти для майстра та підмайстра.
public abstract class Staff : IRepairer, IAppraiser
{
    protected Staff(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Ім'я обов'язкове", nameof(name));
        Name = name.Trim();
    }
    public string Name { get; }
    public abstract TimeSpan WorkdayDuration { get; }
    public abstract TimeSpan AssessmentDuration { get; }
    public abstract bool CanRepair(Item item);
    public abstract bool CanAppraise(Item item);
    public abstract decimal Appraise(Item item);
    public abstract TimeSpan GetRepairDuration(int level);
    public virtual TimeSpan GetMasterAssistanceDuration(Item item) => TimeSpan.Zero;

    // Віртуальний метод, який підмайстер перевизначає (зворотний порядок).
    public virtual IReadOnlyList<Item> OrderRepairQueue(IEnumerable<Item> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        return items.OrderByDescending(x => GetRepairDuration(x.Level)).ToList().AsReadOnly();
    }
    public virtual string DescribeWork() => $"{Name}: робочий день {WorkdayDuration.TotalHours:0.#} год.";
}
