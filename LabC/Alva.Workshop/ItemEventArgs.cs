namespace Alva.Workshop;

/// <summary>Дані події: річ і пов'язаний із нею учасник (за наявності).</summary>
public sealed class ItemEventArgs : EventArgs
{
    public Item Item { get; }
    public string Message { get; }
    public ItemEventArgs(Item item, string message)
    {
        Item = item ?? throw new ArgumentNullException(nameof(item));
        Message = message ?? throw new ArgumentNullException(nameof(message));
    }
}

/// <summary>Власний делегат повідомлення про приймання речі.</summary>
public delegate void ItemReceivedHandler(object sender, ItemEventArgs e);
