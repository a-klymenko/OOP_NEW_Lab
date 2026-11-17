namespace Alva.Workshop;

// Головний майстер. 9 годин роботи, 15 хвилин на оцінювання.
public class Master : IRepairer, IAppraiser
{
    public string Name { get; set; } = string.Empty;
    public TimeSpan WorkdayDuration => TimeSpan.FromHours(9);
    public TimeSpan AssessmentDuration => TimeSpan.FromMinutes(15);

    public Master(string name) => throw new NotImplementedException();
    public bool CanRepair(Item item) => throw new NotImplementedException();
    public TimeSpan GetRepairDuration(int level) => throw new NotImplementedException();
    public TimeSpan GetMasterAssistanceDuration(Item item) => throw new NotImplementedException();
    public bool CanAppraise(Item item) => throw new NotImplementedException();
    public decimal Appraise(Item item) => throw new NotImplementedException();
    public TimeSpan GetDiscussionDuration(int level) => throw new NotImplementedException();
    public IReadOnlyList<Item> OrderRepairQueue(IEnumerable<Item> items)
        => throw new NotImplementedException(); // від найдовшого ремонту
}
