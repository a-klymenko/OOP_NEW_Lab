namespace Alva.Workshop;

// Запис прийому створює і зберігає майстерня — композиція.
public sealed class Appointment
{
    public Customer Customer { get; }
    public Item Item { get; }
    public DateTime StartsAt { get; }
    public AppointmentKind Kind { get; }
    public TimeSpan Duration { get; }
    internal Appointment(Customer customer, Item item, DateTime startsAt, AppointmentKind kind, TimeSpan duration)
    {
        Customer = customer ?? throw new ArgumentNullException(nameof(customer));
        Item = item ?? throw new ArgumentNullException(nameof(item));
        if (duration <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(duration));
        StartsAt = startsAt; Kind = kind; Duration = duration;
    }
}
