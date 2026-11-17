namespace Alva.Workshop;

// Композиція: реєстраційний запис створює майстерня; не передається іншій майстерні.
public class Appointment
{
    public Customer Customer { get; } = null!;
    public Item Item { get; } = null!;
    public DateTime StartsAt { get; }
    public AppointmentKind Kind { get; }
    public TimeSpan Duration { get; }

    public Appointment(Customer customer, Item item, DateTime startsAt,
        AppointmentKind kind, TimeSpan duration)
    {
        throw new NotImplementedException();
    }
}
