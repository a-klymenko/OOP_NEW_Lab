namespace Alva.Workshop;

public sealed class Apprentice : Staff
{
    public Master Mentor { get; }
    public Apprentice(string name, Master mentor) : base(name) => Mentor = mentor ?? throw new ArgumentNullException(nameof(mentor));
    public override TimeSpan WorkdayDuration => TimeSpan.FromMinutes(450);
    public override TimeSpan AssessmentDuration => TimeSpan.FromHours(1);
    public override bool CanRepair(Item item) => item is not null && item.Level is >= 1 and <= 4 &&
        (item.Purpose != ItemPurpose.CustomerRepair || item.Level <= 3) && !item.NeedsMasterAssessment;
    public override bool CanAppraise(Item item) => item is not null && item.Level is >= 1 and <= 3;
    public override decimal Appraise(Item item)
    {
        if (!CanAppraise(item)) throw new InvalidOperationException("Потрібна оцінка майстра");
        return item.CalculateFinalPrice();
    }
    public override TimeSpan GetRepairDuration(int level) => level switch
    {
        1 => TimeSpan.FromHours(1), 2 => TimeSpan.FromHours(2),
        3 => TimeSpan.FromHours(4), 4 => TimeSpan.FromMinutes(330),
        _ => throw new ArgumentOutOfRangeException(nameof(level), "Підмайстер не ремонтує цей рівень")
    };
    public override TimeSpan GetMasterAssistanceDuration(Item item) => item is not null && CanRepair(item) && item.Level == 4
        ? TimeSpan.FromMinutes(30) : TimeSpan.Zero;
    public bool NeedsMasterHelp(Item item) => item is not null && (!CanRepair(item) || item.Level == 4);
    public bool AcceptForResaleAtOwnRisk(Item item)
    {
        if (item is null || item.Purpose == ItemPurpose.CustomerRepair || item.Level <= 3) return false;
        item.NeedsMasterAssessment = true;
        item.Status = ItemStatus.AwaitingAssessment;
        return true;
    }
    public override IReadOnlyList<Item> OrderRepairQueue(IEnumerable<Item> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        return items.Where(CanRepair).OrderBy(x => GetRepairDuration(x.Level)).ToList().AsReadOnly();
    }
    public override string DescribeWork() => $"Підмайстер {Name}: складність до 4; {WorkdayDuration.TotalHours:0.#} год.";
}
