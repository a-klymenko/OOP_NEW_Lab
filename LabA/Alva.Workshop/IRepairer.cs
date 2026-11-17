namespace Alva.Workshop;

// Контракт ремонту. І Master, і Apprentice реалізують цей інтерфейс.
public interface IRepairer
{
    bool CanRepair(Item item);
    TimeSpan GetRepairDuration(int level);
    TimeSpan GetMasterAssistanceDuration(Item item);
}
