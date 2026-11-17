namespace Alva.Workshop;

// Підмайстер. 7,5 годин роботи; обмеження за рівнем і призначенням речі.
public class Apprentice : IRepairer, IAppraiser
{
    public string Name { get; set; } = string.Empty;
    public Master Mentor { get; } = null!; // агрегація — майстер існує окремо
    public TimeSpan WorkdayDuration => TimeSpan.FromMinutes(450);
    public TimeSpan AssessmentDuration => TimeSpan.FromHours(1);

    public Apprentice(string name, Master mentor) => throw new NotImplementedException();
    public bool CanRepair(Item item) => throw new NotImplementedException();
    public TimeSpan GetRepairDuration(int level) => throw new NotImplementedException();
    public TimeSpan GetMasterAssistanceDuration(Item item) => throw new NotImplementedException();
    public bool CanAppraise(Item item) => throw new NotImplementedException();
    public decimal Appraise(Item item) => throw new NotImplementedException();
    public bool AcceptForResaleAtOwnRisk(Item item) => throw new NotImplementedException();
    public bool NeedsMasterHelp(Item item) => throw new NotImplementedException();
    public IReadOnlyList<Item> OrderRepairQueue(IEnumerable<Item> items) => throw new NotImplementedException(); // від найшвидшого ремонту
}
