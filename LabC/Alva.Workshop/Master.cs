namespace Alva.Workshop;

public sealed class Master : Staff
{
    public Master(string name) : base(name) { }
    public override TimeSpan WorkdayDuration => TimeSpan.FromHours(9);
    public override TimeSpan AssessmentDuration => TimeSpan.FromMinutes(15);
    public override bool CanRepair(Item item) => item is not null && item.Level is >= 1 and <= 5;
    public override bool CanAppraise(Item item) => item is not null && item.Level is >= 1 and <= 5;
    public override decimal Appraise(Item item)
    {
        if (!CanAppraise(item)) throw new ArgumentException("Річ не можна оцінити", nameof(item));
        item.NeedsMasterAssessment = false;
        return item.CalculateFinalPrice();
    }
    public override TimeSpan GetRepairDuration(int level) => level switch
    {
        1 => TimeSpan.FromMinutes(15), 2 => TimeSpan.FromMinutes(45),
        3 => TimeSpan.FromHours(2), 4 => TimeSpan.FromMinutes(210),
        5 => TimeSpan.FromHours(5),
        _ => throw new ArgumentOutOfRangeException(nameof(level))
    };
    public TimeSpan GetDiscussionDuration(int level)
    {
        if (level is < 1 or > 5) throw new ArgumentOutOfRangeException(nameof(level));
        return TimeSpan.FromMinutes(12 * level);
    }
    public override string DescribeWork() => $"Майстер {Name}: складність 1–5; {WorkdayDuration.TotalHours:0.#} год.";
}
