namespace Alva.Workshop;

// Контракт оцінювання речей.
public interface IAppraiser
{
    bool CanAppraise(Item item);
    decimal Appraise(Item item);
    TimeSpan AssessmentDuration { get; }
}
